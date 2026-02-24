using Domain.Entities;
using System.Reflection;

namespace Application.UnitTests.Common.Factories
{
    public static class CouponFactory
    {
        public static Coupon CreateWithId(int id)
        {
            var coupon = (Coupon)Activator.CreateInstance(typeof(Coupon), nonPublic: true)!;

            typeof(Coupon)
                .GetProperty(nameof(Coupon.CouponId), BindingFlags.Public | BindingFlags.Instance)
                ?.SetValue(coupon, id);

            return coupon;
        }
    }
}
