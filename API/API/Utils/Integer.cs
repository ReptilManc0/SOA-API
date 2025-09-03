namespace API.Utils
{
    public class Integer
    {
        public static int ConvertInt32(string value)
        {
            return Int32.Parse(value);
        }
        public static double ConvertDouble(string value)
        {
            return Double.Parse(value);
        }
    }
}
