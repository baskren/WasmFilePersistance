using System.Runtime.InteropServices.JavaScript;

namespace WasmFilePersistance;

public static partial class WasmInterop
{
    [JSImport("globalThis.WasmFilePersistance_IdbfsEnabled")]
    public static partial bool IsIdbfsEnabled();
    
    
    [JSImport("globalThis.SetCookie")]
    private static partial void SetCookie(string cookieString);

    public static void SetCookie(string name, string value, DateTimeOffset expires = default(DateTimeOffset),
        string path = "/")
    {
        if (expires == default(DateTimeOffset))
            expires = DateTimeOffset.MaxValue;
        
        var cookieString = $"{name}={value}; expires={expires.UtcDateTime:ddd, dd MMM yyyy HH:mm:ss} GMT; path={path}";
        SetCookie(cookieString);
    }
    
    [JSImport("globalThis.GetCookies")]
    private static partial string GetCookiesString();

    public static bool TryGetCookie(string name, out string value)
    {
        value = string.Empty;;
        var cookieString = GetCookiesString();
        var cookies = cookieString.Split(';');
        foreach (var cookie in cookies)
        {
            var cookieParts = cookie.Split('=');
            var cookieName = cookieParts[0].Trim();
            if (cookieName != name)
                continue;
            
            if (cookieParts.Length >= 2)
                value= cookieParts[1];

            return true;
        }
        
        return false;
    }    
}
