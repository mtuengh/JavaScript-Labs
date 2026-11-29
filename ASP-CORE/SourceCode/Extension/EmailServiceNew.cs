using System.Net;
using System.Net.Mail;

namespace MSSV_HoVaTen.Extension;

public static class EmailServiceNew
{
    public static async Task<bool> SendMailGoogleSmtp(
        string from,
        string to,
        string subject,
        string body,
        string username,
        string password)
    {
        try
        {
            using var message = new MailMessage();

            message.From = new MailAddress(
                from, "MINH TUE CINEMA");

            message.To.Add(to);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var smtp = new SmtpClient(
                "smtp.gmail.com", 587);

            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = false;

            smtp.Credentials = new NetworkCredential(
                username, password);

            await smtp.SendMailAsync(message);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "Loi gui email: " + ex.Message);

            return false;
        }
    }
}