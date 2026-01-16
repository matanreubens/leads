using Leads.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Leads.Asset
{
    public class Utils
    {
        static string smtpServer = "mailing.stagent.co.il";
        static int smtpPort = 465 ;
        static string smtpUser = "do-not-replay@stagent.co.il";
        static string smtpPassword = "[xYymNSjKRqT";
        public static async Task SendStatusChangeEmail(string agentName, string agentEmail, Lead lead, string oldStatus, string newStatus)
        {
           
            // Email Details
            string receiverEmail = agentEmail;
            string subject = "עדכון סטטוס ליד";
            string htmlBody = $@"
            <html>
                <body dir='rtl' style='font-family: Arial, sans-serif;'>
                    <h2 style='color: blue;'>שלום {agentName}!</h2>
                    <p>הסטטוס של הליד {lead.FirstName} {lead.LastName} שונה מ-{oldStatus} ל-{newStatus}.</p>
                    <p>פרטי הליד:</p>
                    <p>שם: {lead.FirstName} {lead.LastName}</p>
                    <p>טלפון: {lead.Phone}</p>
                    <p>סוג ביטוח: {lead.InsuranceType}</p>
                    <p>בברכה,</p>
                    <p>מערכת ניהול לידים</p>
                </body>
            </html>";
         
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("No Reply", smtpUser));
                message.To.Add(new MailboxAddress("", receiverEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = htmlBody };
                //message.Body = new TextPart("plain") { Text = body };
                using (var client = new SmtpClient())
                {
                    client.Connect(smtpServer, smtpPort, SecureSocketOptions.SslOnConnect);
                    client.Authenticate(smtpUser, smtpPassword);
                    client.Send(message);
                    client.Disconnect(true);
                }

                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }          
        }
        public static async Task SendNewLeadEmail(string agentName, string agentEmail, Lead lead)
        {

            // Email Details
            string receiverEmail = agentEmail;
            string subject = "ליד חדש נכנס";
            string htmlBody = $@"
            <html>
                <body dir='rtl' style='font-family: Arial, sans-serif;'>
                    <h2 style='color: blue;'>שלום {agentName}!</h2>                   
                    <p>פרטי הליד:</p>
                    <p>שם: {lead.FirstName} {lead.LastName}</p>
                    <p>טלפון: {lead.Phone}</p>
                    <p>סוג ביטוח: {lead.InsuranceType}</p>
                    <p>בברכה,</p>
                    <p>מערכת ניהול לידים</p>
                </body>
            </html>";

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("No Reply", smtpUser));
                message.To.Add(new MailboxAddress("", receiverEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = htmlBody };
                //message.Body = new TextPart("plain") { Text = body };
                using (var client = new SmtpClient())
                {
                    client.Connect(smtpServer, smtpPort, SecureSocketOptions.SslOnConnect);
                    client.Authenticate(smtpUser, smtpPassword);
                    client.Send(message);
                    client.Disconnect(true);
                }

                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }
    }
}
