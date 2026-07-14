using System;
using System.Net.Http;

namespace Clinic.Sdk.Shared.Utilities;

public static class HttpClientHelper
{
    public static HttpClient GetHttpClient(string baseAddress)
    {
        return new HttpClient { BaseAddress = new Uri(baseAddress) };
    }
}
