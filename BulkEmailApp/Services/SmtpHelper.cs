using MailKit.Net.Smtp;
using MimeKit;

public static class SmtpHelper
{
    public static async Task<bool> SendTestEmailAsync(string email, string password)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(email));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "Login Confirmation";
        message.Body = new TextPart("plain") { Text = "You have successfully logged in to Bulk Email App." };

        using var client = new SmtpClient();
        await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(email, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
        return true;
    }

    //public static async Task SendEmailAsync(string email, string password, string toEmail, string subject, string body)
    //{
    //    var message = new MimeMessage();
    //    message.From.Add(MailboxAddress.Parse(email));
    //    message.To.Add(MailboxAddress.Parse(toEmail));
    //    message.Subject = subject;
    //    message.Body = new TextPart("html") { Text = body };

    //    using var client = new SmtpClient();
    //    await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
    //    await client.AuthenticateAsync(email, password);
    //    await client.SendAsync(message);
    //    await client.DisconnectAsync(true);
    //}
    public static async Task SendEmailAsync(
    string email,
    string password,
    string toEmail,
    string subject,
    string body,
    byte[] attachmentData = null,
    string attachmentName = null)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(email));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

        // Create the HTML body part
        var bodyPart = new TextPart("html")
        {
            Text = body
        };

        MimeEntity finalBody;

        if (attachmentData != null && attachmentName != null)
        {
            // Create the attachment part
            var attachmentPart = new MimePart()
            {
                Content = new MimeContent(new MemoryStream(attachmentData)),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = attachmentName
            };

            // Combine body and attachment into multipart/mixed
            var multipart = new Multipart("mixed");
            multipart.Add(bodyPart);
            multipart.Add(attachmentPart);

            finalBody = multipart;
        }
        else
        {
            // Just the body without attachment
            finalBody = bodyPart;
        }

        message.Body = finalBody;

        using var client = new MailKit.Net.Smtp.SmtpClient();
        await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(email, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }



   
}
