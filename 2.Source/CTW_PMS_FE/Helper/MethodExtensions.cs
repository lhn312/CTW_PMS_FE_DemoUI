using System.ComponentModel;
using System.Globalization;

namespace CTW_PMS_FE.Helper
{
    public static class MethodExtensions
    {
        public static bool IsNullOrEmpty(this object input)
        {
            return string.IsNullOrEmpty(input + string.Empty);
        }

        public static bool IsNotNullOrEmpty(this object input)
        {
            return !string.IsNullOrEmpty(input + string.Empty);
        }

        public static T ConvertType<T>(this object obj, string pattern = "")
        {
            try
            {
                if (obj.GetType().IsEnum) return (T)Convert.ChangeType(string.Empty, typeof(T));

                var str = obj + string.Empty;
                if (!string.IsNullOrEmpty(pattern) && string.IsNullOrEmpty(str)) return (T)Convert.ChangeType(string.Empty, typeof(T));
                if (string.IsNullOrEmpty(pattern))
                {
                    if (typeof(T) == typeof(DateTime) && CultureInfo.CurrentCulture.Name == "en-US")
                    {
                        str = str.Replace("/", "-");
                        var arrDateTime = str.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);
                        var arrDatePart = arrDateTime[0].Split(new[] { "-" }, StringSplitOptions.RemoveEmptyEntries);
                        str = $"{arrDatePart[2]}-{arrDatePart[1]}-{arrDatePart[0]}" + (arrDateTime.Length > 1 ? $" {arrDateTime[1]}" : string.Empty);
                    }

                    return (T)Convert.ChangeType(str, typeof(T));
                }

                str = str.Replace("SA", "AM").Replace("CH", "PM");
                return (T)Convert.ChangeType(Convert.ToDateTime(str).ToString(pattern), typeof(T));
            }
            catch (Exception)
            {
                if (typeof(T) == typeof(string)) return (T)Convert.ChangeType(string.Empty, typeof(T));
                if (typeof(T).IsValueType && Nullable.GetUnderlyingType(typeof(T)) == null)
                {
                    return (T)Activator.CreateInstance(typeof(T))!;
                }

                return default!;
            }
        }

        public static string GetDescription(this Enum genericEnum)
        {
            if (genericEnum == null) return string.Empty;
            var genericEnumType = genericEnum.GetType();
            var memberInfo = genericEnumType.GetMember(genericEnum.ToString());
            if (memberInfo.Length > 0)
            {
                var attribs = memberInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attribs.Any())
                {
                    return ((DescriptionAttribute)attribs.ElementAt(0)).Description;
                }
            }

            return genericEnum.ToString();
        }

        public static long? ConvertToUnixTime(this DateTime? dateTime)
        {
            if (!dateTime.HasValue) return null;

            if (dateTime.Value == DateTime.MinValue || dateTime.Value == DateTime.MaxValue)
                return null;

            try
            {
                var dto = new DateTimeOffset(dateTime.Value);
                return dto.ToUnixTimeSeconds();
            }
            catch (ArgumentOutOfRangeException)
            {
                return null;
            }
        }
    }
}
