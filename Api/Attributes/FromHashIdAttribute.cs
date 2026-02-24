using Infrastructure.Binders;
using Microsoft.AspNetCore.Mvc;

namespace Api.Attributes
{
    [AttributeUsage(AttributeTargets.Parameter)]
    public class FromHashIdAttribute : ModelBinderAttribute
    {
        public FromHashIdAttribute() : base(typeof(HashIdModelBinder)) { }
    }
}
