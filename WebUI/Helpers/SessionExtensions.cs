using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Ecommerce345.Helpers // Not: Namespace matches your Web project
{
    public static class SessionExtensions
    {
        // 1. Metod: Sepete Veri Kaydetme (Set)
        public static void SetJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // 2. Metod: Sepetten Veri Okuma (Get)
        public static T? GetJson<T>(this ISession session, string key)
        {
            var sessionData = session.GetString(key);
            return sessionData == null ? default : JsonSerializer.Deserialize<T>(sessionData);
        }
    }
}