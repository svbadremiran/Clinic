using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Microsoft.JSInterop;
using System;

namespace Clinic.Client.Services;

[ScopedService]
public class StoreContext(IJSRuntime jsRuntime) : IStoreContext
{
    private const string CookieName = "ActiveStoreId";
    private Guid? _storeId;
    private bool _initialized;

    public Guid? GetStoreId()
    {
        if (!_initialized)
        {
            _initialized = true;
            if (jsRuntime is IJSInProcessRuntime inProcessRuntime)
            {
                try
                {
                    var cookieValue = inProcessRuntime.Invoke<string>("eval", 
                        $"document.cookie.split('; ').find(row => row.startsWith('{CookieName}='))?.split('=')[1] || ''");
                    if (Guid.TryParse(cookieValue, out var storeId))
                    {
                        _storeId = storeId;
                    }
                }
                catch
                {
                    // Suppress error during pre-rendering
                }
            }
        }
        return _storeId;
    }

    public void SetStoreId(Guid? storeId)
    {
        _storeId = storeId;
        _initialized = true;
        
        var cookieString = storeId.HasValue 
            ? $"{CookieName}={storeId.Value}; path=/; max-age=31536000; SameSite=Strict; Secure" 
            : $"{CookieName}=; path=/; max-age=0; SameSite=Strict; Secure";
            
        _ = jsRuntime.InvokeVoidAsync("eval", $"document.cookie = '{cookieString}'");
    }
}
