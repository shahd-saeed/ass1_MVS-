using Microsoft.AspNetCore.Mvc;

namespace ass1mvc.Controllers
{
    public class MembersController : Controller
    {
        public IActionResult Index()// excute by default when call controller without action name 
        {
            return View();
        }
        public ActionResult getmembers(int id)//id must same as route parameter name in route pattern to map it automaticly to this parameter

        // optional and default value for  un matched
        {
            return RedirectToRoute("members");
        }
    }
}
