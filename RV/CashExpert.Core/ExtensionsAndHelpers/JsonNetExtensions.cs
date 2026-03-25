using Newtonsoft.Json;

namespace System
{
    //Created by Tamerlan Rustambeyli, 5/7/2018 5:24:48 PM
    public static class JsonNetExtensions
    {
        

        public static string SerializeToJson(this object value)
        {
            return JsonConvert.SerializeObject(value, Formatting.Indented, GetSettings());
        }
        private static JsonSerializerSettings GetSettings()
        {
            return new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore, Formatting = Formatting.Indented };
        }
    }
}
