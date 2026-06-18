using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace Turochkin50321.UI.Extensions;

public static class SessionExtension
{
    public static void Set<T>(this ISession session, string key, T item)
    {
        var json = JsonSerializer.Serialize(item);
        session.SetString(key, json);
    }

    public static T? Get<T>(this ISession session, string key)
    {
        var json = session.GetString(key);

        return json == null
            ? default
            : JsonSerializer.Deserialize<T>(json);
    }
}
