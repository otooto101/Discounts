namespace TestUtilities.Extensions
{
    public static class TestingExtensions
    {
        public static void SetPrivateProperty(this object obj, string propertyName, object value)
        {
            var prop = obj.GetType().GetProperty(propertyName);
            prop?.SetValue(obj, value);
        }
    }
}
