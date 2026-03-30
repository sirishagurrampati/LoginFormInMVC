using LoginFormInMVC.IRepository;
using LoginFormInMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoginFormInMVC.Controllers
{
    public class StudentController1 : Controller
    {
        private readonly ILogin _loginRepo;
        public StudentController1(ILogin loginRepo)
        {
            _loginRepo = loginRepo;
        }
        public IActionResult Index()
        {
            List<LoginModel>list=_loginRepo.GetAll();
            return View(list);
        }
        public IActionResult Insert()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Insert(LoginModel model)
        {
            int insert1=_loginRepo.Insert(model);
            return RedirectToAction("Index");
        }
    }
}
