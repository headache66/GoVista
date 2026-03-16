using System;
using System.Web;
namespace ProjectVers1
{
    public class Global : HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var response = HttpContext.Current.Response;

            response.Headers.Remove("Access-Control-Allow-Origin");

            //response.AddHeader("Access-Control-Allow-Origin", "http://localhost:44318");
            //response.AddHeader("Access-Control-Allow-Credentials", "true");
            response.AddHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
            response.AddHeader("Access-Control-Allow-Headers", "Content-Type");

            if (HttpContext.Current.Request.HttpMethod == "OPTIONS")
            {
                response.StatusCode = 200;
                response.End();
            }
        }
    }
}