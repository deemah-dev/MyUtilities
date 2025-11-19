using System.Text;

namespace Extentions
{
    public static class StringHelper
    {
        public static string Encrypt(this string text)
        {
            StringBuilder stringBuilder = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                stringBuilder.Append((char)((byte)c + 5));
            }

            return stringBuilder.ToString();
        }

    }
}
