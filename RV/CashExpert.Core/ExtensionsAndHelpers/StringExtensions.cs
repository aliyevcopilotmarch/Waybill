using CashExpert.Core.Services;
using Newtonsoft.Json;

namespace System
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 5:25:25 PM
    public static class StringExtensions
    {
        public static T DeserializeAsJson<T>(this string json)
        {
            try
            {
                if (json.IsEmpty()) return default(T);

                return JsonConvert.DeserializeObject<T>(json);
            }
            catch(Exception ex)
            {
                Logger.WriteTextAsync($"Error, when try to deserialize JSON {json} to type {typeof(T).Name}, {ex.Message}");
                return default(T);
            }
        }

        public static bool IsEmpty(this string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }
    }
}
