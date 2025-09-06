using ThriveraAPI.Models;

namespace ThriveraAPI.Interface
{
    public interface IAuthHelper
    {
        User.Details GetLogin(User.Login model);
    }
}
