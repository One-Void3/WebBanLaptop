using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace Web_Ban_Laptop.App_Start
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // 1. Cho phép sử dụng attribute routing
            config.MapHttpAttributeRoutes();

            // 2. Route mặc định cho Web API (QUAN TRỌNG: Đã thêm {action})
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // 3. Cấu hình ép kiểu trả về JSON (Bỏ XML để JavaScript dễ đọc)
            var appXmlType = config.Formatters.XmlFormatter.SupportedMediaTypes.FirstOrDefault(t => t.MediaType == "application/xml");
            config.Formatters.XmlFormatter.SupportedMediaTypes.Remove(appXmlType);
        }
    }
}