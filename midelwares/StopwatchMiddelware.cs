using System.Diagnostics;

namespace ass1mvc.midelwares
{
    public class StopwatchMiddelware
    {
        private readonly RequestDelegate next;

        public StopwatchMiddelware(RequestDelegate next)// address(methode) of next middelware in pipline
        {
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
         
           var w=Stopwatch.StartNew();
            await next(context);
            w.Stop();// stop watch after next middelware finish and back to response
            var elapsed = w.ElapsedMilliseconds;
            Console.WriteLine($" rerq path {context.Request.Path}: Request took {elapsed} ms");
        }




    }
}
