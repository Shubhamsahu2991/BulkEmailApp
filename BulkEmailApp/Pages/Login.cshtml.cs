using BulkEmailApp.Modal;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

public class LoginModel : PageModel
{
    private readonly AppDbContext _dbContext;

    public LoginModel(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [BindProperty]
    public string Email { get; set; }

    [BindProperty]
    public string Password { get; set; }

    [BindProperty]
    public string OtpInput { get; set; }

    public string ErrorMessage { get; set; }
    public string SuccessMessage { get; set; }
    public bool IsOtpGenerated { get; set; }
    public int OtpCooldownLeft { get; set; }

    public async Task<IActionResult> OnPostAsync(string action)
    {
        if (action == "generate")
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter both Email and Password before generating OTP.";
                return Page();
            }

            // Check if cooldown exists
            var lastOtpTimeStr = HttpContext.Session.GetString("LastOtpTime");
            if (lastOtpTimeStr != null && long.TryParse(lastOtpTimeStr, out long lastTicks))
            {
                var lastTime = new DateTime(lastTicks);
                var diff = DateTime.UtcNow - lastTime;
                if (diff.TotalSeconds < 60)
                {
                    IsOtpGenerated = true;
                    OtpCooldownLeft = 60 - (int)diff.TotalSeconds;
                    ErrorMessage = $"Please wait {OtpCooldownLeft} seconds before requesting another OTP.";
                    return Page();
                }
            }

            var otp = new Random().Next(100000, 999999).ToString();

            HttpContext.Session.SetString("LoginOtp", otp);
            HttpContext.Session.SetString("LoginEmail", Email);
            HttpContext.Session.SetString("LoginPassword", Password);
            HttpContext.Session.SetString("LastOtpTime", DateTime.UtcNow.Ticks.ToString());

            try
            {
                await SmtpHelper.SendEmailAsync(
                    Email,
                    Password,
                    Email,
                    "Your OTP Code",
                    $"Your OTP is: <b>{otp}</b>");

                SuccessMessage = "OTP sent to your email.";
                IsOtpGenerated = true;
                OtpCooldownLeft = 60;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to send OTP: {ex.Message}";
            }

            return Page();
        }
        else if (action == "verify")
        {
            var storedOtp = HttpContext.Session.GetString("LoginOtp");
            var storedEmail = HttpContext.Session.GetString("LoginEmail");
            var storedPassword = HttpContext.Session.GetString("LoginPassword");

            if (storedOtp == null || storedEmail == null || storedPassword == null)
            {
                ErrorMessage = "Session expired. Please generate OTP again.";
                return Page();
            }

            if (OtpInput == storedOtp)
            {
                var smtpInfo = new { Email = storedEmail, Password = storedPassword };
                var smtpJson = JsonSerializer.Serialize(smtpInfo);

                //insert smtpinfo in user modal

                var userRecord = new User
                {
                    Email = smtpInfo.Email,
                    AppPassword = smtpInfo.Password,
                    OtpCode = storedOtp,
                    OtpGeneratedAt = DateTime.Now
                };
                _dbContext.Users.Add(userRecord);
                await _dbContext.SaveChangesAsync();


                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, storedEmail),
                    new Claim("SmtpInfo", smtpJson)
                };

                var identity = new ClaimsIdentity(claims, "MyCookieAuth");
                await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(identity));

                // Send login confirmation
                try
                {
                    await SmtpHelper.SendEmailAsync(
                        storedEmail,
                        storedPassword,
                        storedEmail,
                        "✅ Successful Login",
                        $"Hello,<br/><br/>This confirms you logged in successfully on <b>{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC</b>."
                    );
                }
                catch (Exception ex)
                {
                    // Ignore confirmation email failures
                }

                HttpContext.Session.Clear();
                return RedirectToPage("/Dashboard");
            }
            else
            {
                ErrorMessage = "Invalid OTP.";
                IsOtpGenerated = true;
                return Page();
            }
        }

        ErrorMessage = "Unknown action.";
        return Page();
    }

    public void OnGet()
    {
        // Optionally clear any old session on GET
        HttpContext.Session.Remove("LoginOtp");
        HttpContext.Session.Remove("LoginEmail");
        HttpContext.Session.Remove("LoginPassword");
        HttpContext.Session.Remove("LastOtpTime");
    }
}
