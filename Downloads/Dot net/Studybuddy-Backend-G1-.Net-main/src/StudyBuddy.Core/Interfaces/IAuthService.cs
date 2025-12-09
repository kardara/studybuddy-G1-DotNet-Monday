using StudyBuddy.Core.Models.Domain;
using System.Threading.Tasks;

namespace StudyBuddy.Core.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(User user, string password);
        Task<string?> LoginAsync(string email, string password);
    }
}
