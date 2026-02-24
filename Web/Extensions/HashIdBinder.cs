using Infrastructure.Binders;
using Microsoft.AspNetCore.Mvc;

namespace Web.Extensions
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public class FromHashIdAttribute : ModelBinderAttribute
    {
        public FromHashIdAttribute() : base(typeof(HashIdModelBinder)) { }
    }
}
