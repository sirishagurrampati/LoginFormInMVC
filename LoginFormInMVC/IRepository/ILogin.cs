using LoginFormInMVC.Models;

namespace LoginFormInMVC.IRepository
{
    public interface ILogin
    {
        List<LoginModel> GetAll();
        int Insert(LoginModel model);
    }
}
