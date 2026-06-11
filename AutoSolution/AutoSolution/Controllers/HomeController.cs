using AutoSolution.Models;
using AutoSolution.Pages;

using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
namespace AutoSolution.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Contact([FromBody] ContactModel model)
        {


            var fromEmail = "khalsaservice51@gmail.com";//Bscabs1515@gmail.com";//khalsaservice51@gmail.com


            // 🔹 Inline HTML Email Template
            var emailBody = $@"
        <html>
        <body style='font-family: Arial, sans-serif; background-color: #f4f4f4; padding: 20px;'>
            <div style='max-width: 600px; background-color: #ffffff; padding: 20px; border-radius: 8px;'>
                <h2 style='color: #2c3e50;'>New Garage Inquiry 🚗</h2>
                <hr />

                <p><strong>Name:</strong> {model.Name}</p>
                <p><strong>Email:</strong> {model.Email}</p>
                <p><strong>Phone:</strong> {model.Phone}</p>
               

                <p><strong>Message:</strong></p>
                <p style='background:#f9f9f9; padding:10px; border-left:4px solid #3498db;'>
                    {model.Message}
                </p>

                <br />
                <p style='font-size:12px; color:#888;'>
                    This inquiry was submitted from your garage website.
                </p>
            </div>
        </body>
        </html>";

            // same as credential email
            var appPassword = "xrvyehumvrmduhhw"; // 16-digit app password

            var mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, "Khalsa Motors");
            mail.To.Add(model.Email);
            mail.CC.Add("Bscabs1515@gmail.com");
            mail.Subject = "New Garage Service Inquiry";
            mail.Body = emailBody;
            mail.IsBodyHtml = true;

            var smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
            smtp.EnableSsl = true;

            smtp.Send(mail);

            //var mailMessage = new MailMessage
            //{
            //    From = new MailAddress(fromEmail, "Garage Website"),
            //    Subject = "New Garage Service Inquiry",
            //    Body = emailBody,
            //    IsBodyHtml = true
            //};

            //mailMessage.To.Add(toEmail);

            //var smtpClient = new SmtpClient("smtp.gmail.com", 587)
            //{
            //    Credentials = new NetworkCredential(fromEmail, "Baaz1313"),
            //    EnableSsl = true
            //};

            //smtpClient.Send(mailMessage);

            return RedirectToAction("Index", "Home");

        }
    }
}
