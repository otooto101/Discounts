using FormHelper;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Web.Extensions
{
    public static class UrlHelperExtensions
    {
        public static RedirectToActionResult RedirectToAction<TController>(
            this ControllerBase controller,
            string actionName,
            object? routeValues = null) where TController : ControllerBase
        {
            var controllerName = typeof(TController).Name;

            if (controllerName.EndsWith("Controller"))
            {
                controllerName = controllerName.Substring(0, controllerName.Length - "Controller".Length);
            }

            return controller.RedirectToAction(actionName, controllerName, routeValues);
        }

        public static string? ActionFor<TController>(
                    this IUrlHelper url,
                    string actionName,
                    object? routeValues = null) where TController : ControllerBase
        {
            var type = typeof(TController);
            var controllerName = type.Name;

            if (controllerName.EndsWith("Controller"))
            {
                controllerName = controllerName.Substring(0, controllerName.Length - "Controller".Length);
            }

            var routeDict = new RouteValueDictionary(routeValues);

            var areaAttr = type.GetCustomAttribute<AreaAttribute>();
            if (areaAttr != null && !routeDict.ContainsKey("area"))
            {
                routeDict["area"] = areaAttr.RouteValue;
            }

            return url.Action(actionName, controllerName, routeDict);
        }

        public static IActionResult FormSuccess<TController>(
            this ControllerBase controller,
            string message,
            string actionName,
            object? routeValues = null) where TController : ControllerBase
        {
            var url = controller.Url.ActionFor<TController>(actionName, routeValues);

            return FormResult.CreateSuccessResult(message, url);
        }
    }
}
