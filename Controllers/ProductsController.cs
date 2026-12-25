using ass1mvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace ass1mvc.Controllers
{// special route for specific controller
    [Route("/test/[action]")]// action not optional
    // baseurl/test/ index or{ json, prodcode/2}
    public class ProductsController : Controller
    {


        //public ContentResult Index()
        //{
        //    //BY OBJECT
        //    //ContentResult result = new ContentResult()
        //    //{
        //    //    Content = "Hello from ProductsController.Index()",
        //    //    ContentType = "text/plain"
        //    //    ,
        //    //    StatusCode = 200    

        //    //};

        //    //BY HELPER METHOD
        //    return Content("Hello from ProductsController.Index()", "text/plain");


        //}

        //public ViewResult Index()
        // {
        //     return View();
        // }
        public IActionResult Index()
        {
            return RedirectToRoute("members");
        }


        [HttpGet]
        public JsonResult Geproducts()
        {
            var product = new List<Product>()
            {
                new Product(){ Id=10,name="SHAHD"},
                                new Product(){ Id=88,name="SSSSSS"}

            };
            return Json(product);

        }
        // redirect
        [HttpGet]
        public RedirectResult redirect()
        {
            //   return RedirectToAction(nameof(HomeController.Index));
            return Redirect("https://dotnet.microsoft.com/en-us/download/dotnet-framework");
        }
        public FileResult downloadfile()
        {
            var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/css", "site.css");
            return File(filepath, "site.css", "mycss");
        }
        public FileResult downloadfile2()
        {
            var file2 = System.IO.File.ReadAllBytes("wwwroot/files/University Research Management System (1).pdf");
            return File(file2, "myfile");
        }

        // i action resultn most used
        public ActionResult getid(int id)
        {
            if (id < 0)
                return NotFound();
            else if (id == 0)
                return RedirectToAction(nameof(Geproducts));
            else
                return Json(new Product() { Id = 10, name = "labtop" });

        }
        // special route for special action[annotation]
        //baseurl/products/getproduct
        //   [HttpGet("json")] // baseurl/json
        [HttpGet("prodcode/{id}")]//baseurl/prodcode/1
        public JsonResult getproduct(int id)
        {
            var product = new Product() { Id = 10, name = "labtop" };
            return Json(product);

        }
        [HttpGet]
        //baseurl/products/search/5 => data binded from route 
        // baseurl/products/search?id=5=> data binded from query string 
        //baseurl/products/search/4?id=5=> id=4 because of resbonsability for route
        //public IActionResult search(int id)
        //{
        //    return View();
        //}
        // only query string if we have more than one paramter
        //baseurl/products/search? term="sss"&MINPRICE=7=> id=0 as default// paramters  not casesenstive
        // baseurl/products/search? term="sss"&id=4=> minprice =null => consider 0 value
        //public IActionResult search(string?term,decimal?minprice,int page)
        //{
        //    return View();
        //}
        ///cleancode => action not take more than 2 paramter
        public IActionResult search(Productfilter f)// model binder will take data from query string for after  create object will fill it
        {    //baseurl/products/search? term="sss"&MINPRICE=7& id=5 => same name of property
            return View();
        }
        //take date from query string not same name of paramters
        public IActionResult getbyid( [FromRoute(Name ="id")]int code, [FromQuery(Name ="id2") ]int anotherid)
        {
            return View();
        }





    }
}
  

