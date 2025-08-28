public static class EmailTemplates
{
    public static readonly Dictionary<string, string> Templates = new()
    {
        {
            "Welcome",
            @"
<!DOCTYPE html>
<html>
  <head>
    <meta charset='UTF-8'>
    <title>Welcome</title>
  </head>
  <body style='font-family: Arial, sans-serif; color: #333;'>
    <p>Hello,</p>
    <h2 style='color: #444;'>Welcome to Our Service!</h2>
    <p>Thank you for joining us. We're excited to have you on board.</p>
    <p>If you have any questions, feel free to reply to this email.</p>
    <p style='margin-top:20px;'>Best regards,<br>Your Company Team</p>
  </body>
</html>"
        },
        {
            "Promotion",
            @"
<!DOCTYPE html>
<html>
  <head>
    <meta charset='UTF-8'>
    <title>Special Offer</title>
  </head>
  <body style='font-family: Arial, sans-serif; color: #333;'>
    <p>Hello,</p>
    <h2 style='color: #444;'>Special Offer Just for You!</h2>
    <p>Enjoy 20% off your next order. This exclusive offer is valid for a limited time.</p>
    <p>Use code <strong>PROMO20</strong> at checkout.</p>
    <p style='margin-top:20px;'>Best regards,<br>Your Company Team</p>
  </body>
</html>"
        },
        {
            "ThankYou",
            @"
<!DOCTYPE html>
<html>
  <head>
    <meta charset='UTF-8'>
    <title>Thank You</title>
  </head>
  <body style='font-family: Arial, sans-serif; color: #333;'>
    <p>Hello,</p>
    <h2 style='color: #444;'>Thank You!</h2>
    <p>We appreciate your business and look forward to serving you again.</p>
    <p>If you have feedback, please reply to this email.</p>
    <p style='margin-top:20px;'>Warm regards,<br>Your Company Team</p>
  </body>
</html>"
        }
    };
}
