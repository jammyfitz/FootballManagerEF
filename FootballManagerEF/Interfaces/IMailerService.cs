using System.Threading.Tasks;

namespace FootballManagerEF.Interfaces
{
    public interface IMailerService
    {
        Task<bool> SendStats();
        Task<bool> SendTeams();
        bool SendOKToUser();
        Task<bool> SendCancellation();
    }
}
