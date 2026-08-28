using BootstrapBlazor.Components;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace CTW_PMS_FE.Helper
{
    public static class StringExtension
    {
        public static string EncryptString(this string input, bool useURL = false, bool useHashing = true)
        {
            const string key = "canthowassco";
            byte[] keyArray;
            var toEncryptArray = Encoding.UTF8.GetBytes(input);

            if (useHashing)
            {
                using (var hashmd5 = MD5.Create())
                {
                    keyArray = hashmd5.ComputeHash(Encoding.UTF8.GetBytes(key));
                }
            }
            else
            {
                keyArray = Encoding.UTF8.GetBytes(key);
            }

            using var tdes = TripleDES.Create();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            var cTransform = tdes.CreateDecryptor();
            var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            if (useURL)
            {
                return WebEncoders.Base64UrlEncode(resultArray, 0, resultArray.Length);
            }
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        public static string DecryptString(this string input, bool useURL = false, bool useHashing = true)
        {
            const string key = "canthowassco";
            byte[] keyArray;
            var toEncryptArray = useURL ? WebEncoders.Base64UrlDecode(Uri.UnescapeDataString(input)) : Convert.FromBase64String(Uri.UnescapeDataString(input));

            if (useHashing)
            {
                using (var hashmd5 = MD5.Create())
                {
                    keyArray = hashmd5.ComputeHash(Encoding.UTF8.GetBytes(key));
                }
            }
            else
            {
                keyArray = Encoding.UTF8.GetBytes(key);
            }
            using var tdes = TripleDES.Create();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            var cTransform = tdes.CreateDecryptor();
            var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return Encoding.UTF8.GetString(resultArray);
        }

        public static string ToMd5(this string input)
        {
            using var hashmd5 = MD5.Create();
            return BitConverter.ToString(hashmd5.ComputeHash(Encoding.Default.GetBytes(input))).Replace("-", string.Empty);
        }

        public static string StringToBase64(this string str)
        {
            var byteArray = Encoding.UTF8.GetBytes(str);
            return Convert.ToBase64String(byteArray).Replace("=", "%3d");
        }
        public static string Base64ToString(this string str)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(str.Replace("%3d", "=")));
        }
        public static string UnSign(this string str, bool isJoin = false)
        {
            var source = str ?? string.Empty;
            var regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            var formD = source.Normalize(NormalizationForm.FormD);
            var res = regex.Replace(formD, string.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
            return isJoin ? res.Replace(" ", "-").Replace(".", "-") : res;
        }

        public static DateTimeRangeValue ParseDateRange(this string dateRangeString)
        {
            if (string.IsNullOrWhiteSpace(dateRangeString))
                return new DateTimeRangeValue();

            var separators = new[] { " đến ", " to ", " - ", " d?n " };
            string[] dates = Array.Empty<string>();
            foreach (var sep in separators)
            {
                var parts = dateRangeString.Split(sep, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    dates = parts;
                    break;
                }
            }

            if (dates.Length != 2)
            {
                return new DateTimeRangeValue();
            }

            var culture = new System.Globalization.CultureInfo("vi-VN");
            if (DateTime.TryParseExact(dates[0].Trim(), "dd/MM/yyyy", culture, System.Globalization.DateTimeStyles.None, out var startDate)
                && DateTime.TryParseExact(dates[1].Trim(), "dd/MM/yyyy", culture, System.Globalization.DateTimeStyles.None, out var endDate))
            {
                if (startDate <= endDate)
                {
                    return new DateTimeRangeValue { Start = startDate, End = endDate };
                }
                else
                {
                    return new DateTimeRangeValue();
                }
            }
            else
            {
                return new DateTimeRangeValue();
            }
        }

    }
}
