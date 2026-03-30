using LoginFormInMVC.IRepository;
using LoginFormInMVC.Models;

namespace LoginFormInMVC.Repository
{
    public class Login : ILogin
    {
        private readonly string _Connstring;
        public Login(IConfiguration configuration)
        {
            _Connstring = configuration.GetConnectionString("DefaultConString");
        }
        public List<LoginModel> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
