using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using ClosedXML.Excel;
using BulkEmailApp.Modal;

public class DashboardModel : PageModel
{
    private readonly AppDbContext _dbContext;

    public DashboardModel(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [BindProperty]
    public string SelectedTemplate { get; set; }

    [BindProperty]
    public IFormFile UploadFile { get; set; }

    [BindProperty]
    public IFormFile AttachmentFile { get; set; }

    [BindProperty]
    public string Emails { get; set; }

    [BindProperty]
    public string Subject { get; set; }

    [BindProperty]
    public string Body { get; set; }

    public string SuccessMessage { get; set; }
    public string ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        // Get SMTP credentials  
        var smtpJson = User.Claims.FirstOrDefault(c => c.Type == "SmtpInfo")?.Value;
        if (smtpJson == null)
        {
            ErrorMessage = "SMTP credentials not found.";
            return Page();
        }

        var smtpInfo = JsonSerializer.Deserialize<SmtpCredentials>(smtpJson);

        // Insert User credentials into the database  
        //var userRecord = new User
        //{
        //    Email = smtpInfo.Email,
        //    AppPassword = smtpInfo.Password
        //};
        //_dbContext.Users.Add(userRecord);
        //await _dbContext.SaveChangesAsync();

        var allEmails = new List<string>();

        // Process Excel file  
        if (UploadFile != null && UploadFile.Length > 0)
        {
            using var stream = new MemoryStream();
            await UploadFile.CopyToAsync(stream);

            using var workbook = new XLWorkbook(stream);
            var ws = workbook.Worksheets.First();
            var rows = ws.RangeUsed().RowsUsed().Skip(1);

            foreach (var row in rows)
            {
                var cell = row.Cell(1).GetString();
                if (!string.IsNullOrWhiteSpace(cell))
                    allEmails.Add(cell.Trim());
            }
        }

        // Process manually entered emails  
        if (!string.IsNullOrWhiteSpace(Emails))
        {
            var manual = Emails
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            allEmails.AddRange(manual);
        }

        if (!allEmails.Any())
        {
            ErrorMessage = "Please provide at least one email address.";
            return Page();
        }

        // If template is selected, set body  
        if (!string.IsNullOrWhiteSpace(SelectedTemplate) && EmailTemplates.Templates.ContainsKey(SelectedTemplate))
        {
            Body = EmailTemplates.Templates[SelectedTemplate];
        }

        // Load attachment  
        byte[] attachmentData = null;
        string attachmentName = null;
        if (AttachmentFile != null && AttachmentFile.Length > 0)
        {
            // Validate size  
            if (AttachmentFile.Length > 200 * 1024)
            {
                ErrorMessage = "Attachment size must be 200 KB or less.";
                return Page();
            }

            // Validate extension  
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(AttachmentFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                ErrorMessage = "Only JPG and PNG files are allowed.";
                return Page();
            }

            using var ms = new MemoryStream();
            await AttachmentFile.CopyToAsync(ms);
            attachmentData = ms.ToArray();
            attachmentName = AttachmentFile.FileName;
        }

        int sent = 0;
        foreach (var email in allEmails.Distinct())
        {
            try
            {
                await SmtpHelper.SendEmailAsync(
                    smtpInfo.Email,
                    smtpInfo.Password,
                    email,
                    Subject,
                    Body,
                    attachmentData,
                    attachmentName
                );

                // Log email sending  
                var emailLog = new EmailLog
                {
                    SenderEmail = smtpInfo.Email,
                    Recipients = email,
                    Subject = Subject,
                    Body = Body,
                    SentAt = DateTime.UtcNow
                };
                _dbContext.EmailLogs.Add(emailLog);
                sent++;
            }
            catch (Exception ex)
            {
                ErrorMessage += $"Failed to send to {email}: {ex.Message}\n";

                // Log email failure  
                var emailLog = new EmailLog
                {
                    SenderEmail = smtpInfo.Email,
                    Recipients = email,
                    Subject = Subject,
                    Body = Body,
                    SentAt = DateTime.UtcNow
                };
                _dbContext.EmailLogs.Add(emailLog);
            }
        }

        await _dbContext.SaveChangesAsync();

        SuccessMessage = $"Successfully sent {sent} emails.";
        Emails = string.Empty;
        Subject = string.Empty;
        Body = string.Empty;
        UploadFile = null;
        AttachmentFile = null;
        SelectedTemplate = null;

        ModelState.Clear();
        return Page();
    }

    private class SmtpCredentials
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
