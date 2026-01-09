using App3.Models;
using Microsoft.Extensions.Options;
using RestSharp;

namespace App3.Services;

public class ServiceDeskClient
{
    private readonly string _authToken;
    private readonly RestClient _client;

    public ServiceDeskClient(IOptions<ServiceDeskOptions> options)
    {
        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var serviceDeskOptions = options.Value ?? throw new ArgumentException("ServiceDeskOptions are not configured.", nameof(options));
        if (string.IsNullOrWhiteSpace(serviceDeskOptions.BaseUrl))
        {
            throw new InvalidOperationException("ServiceDeskOptions.BaseUrl is not configured.");
        }

        var authToken = serviceDeskOptions.AuthToken;
        if (string.IsNullOrWhiteSpace(authToken))
        {
            authToken = Environment.GetEnvironmentVariable("SERVICE_DESK_AUTH_TOKEN");
        }

        if (string.IsNullOrWhiteSpace(authToken))
        {
            throw new InvalidOperationException("ServiceDeskOptions.AuthToken is not configured. Set it in appsettings.json or via SERVICE_DESK_AUTH_TOKEN.");
        }

        _authToken = authToken;
        var baseUrl = serviceDeskOptions.BaseUrl.TrimEnd('/') + "/";
        _client = new RestClient(new RestClientOptions(baseUrl)
        {
            MaxTimeout = -1,
        });
    }

    public Task<RestResponse> PostAsync(string relativeUrl, string inputData)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl))
        {
            throw new ArgumentException("Relative url is required.", nameof(relativeUrl));
        }

        var request = new RestRequest(relativeUrl, Method.Post);
        request.AddHeader("authtoken", _authToken);
        request.AlwaysMultipartFormData = true;
        request.AddParameter("input_data", inputData);
        return _client.ExecuteAsync(request);
    }
}
