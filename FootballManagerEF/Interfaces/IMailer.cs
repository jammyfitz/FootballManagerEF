using System.Net.Mail;
using System.Threading.Tasks;

namespace FootballManagerEF.Interfaces
{
    public interface IMailer
    {
        IMailer CreateInstance(SmtpData smtpData, IMailHelper mailHelper);
        MailMessage CreateMail();
        bool SendMail();
        Task SendEmailViaGraphApi();
    }
}
