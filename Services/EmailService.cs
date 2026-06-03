using System.Net.Mail;
using System.Net;


public class EmailService
{
    public string SenderEmail { get; private set; }

    public string SenderPassword { get; private set; }

    public string ReceiverEmail { get; private set; }


    public EmailService(string senderEmail, string senderPassword, string receiverEmail)
    {
        SenderEmail = senderEmail;
        SenderPassword = senderPassword;
        ReceiverEmail = receiverEmail;
    }
    public void SendReport(string report)
    {
        MailMessage mailMessage = new MailMessage();

        mailMessage.From = new MailAddress(SenderEmail);
        mailMessage.To.Add(ReceiverEmail);
        mailMessage.Subject = "Space Mission 2026 Report";
        mailMessage.Body = report;


        SmtpClient smtpClient = new SmtpClient
        {
            Host = "smtp.gmail.com",
            Port = 587,
            EnableSsl = true,
            Credentials = new NetworkCredential(SenderEmail, SenderPassword)
        };

        try
        {
            smtpClient.Send(mailMessage);
            Console.WriteLine("Report sent successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to send email: {ex.Message}");
        }

    }
}