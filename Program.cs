

namespace ass1mvc
{
    using ass1mvc.midelwares;
    public class Program
    {
        
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);// create builer for for config app 

            // Add services to the container.
            //   builder.Services.AddMvcCore();( auth+ valid + controllrr) without views
          //  builder.Services.AddMvc();=> MVVM(ROZOR PAGES)+ MVC



            builder.Services.AddControllersWithViews();// all need services for kesterl ( configrr kesterl)

            var app = builder.Build();// build kesterl

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            // custom middelwware
          //  app.Use(async (context, next) =>
          //  {
          //      Console.WriteLine("Hello from my middleware 1");
          //      await next( context);
          //      Console.WriteLine(" back to my middleware 1");
          //  });
          //app.Run();
          //  app.Use(async (context, next) =>
          //  {
          //      Console.WriteLine("Hello from my middleware 2");
          //      await next(context);
          //      Console.WriteLine(" back to my middleware 2");
          //  });

            app.UseMiddleware<StopwatchMiddelware>();
            app.UseHttpsRedirection();
            app.UseRouting();// add routing middelware to pipline to map url to controller and action

            app.UseAuthorization();

            app.MapStaticAssets();// map static files in wwwroot folder or not in wwroot to url path
            app.MapControllerRoute(
                name: "default",// generalnroute
                pattern: "{controller=Home}/{action=Index}/{id:int?}"// default route if dynamic route not clled in url and if called only controller it will call default action 
                
                );
            app.MapControllerRoute(// special route 
                name: "members",// name of route to call it in url by namewhen use  redirecttoroute
                pattern: "players/{action=Index}",
                defaults: new { controller = "Members" // if static route not found then call this controller

                ,
                    Action = "Index"// when call controller without action if ststic route not found(players) then call this action
                }
                
                );

    

            app.Run();
        }
    }
}
