using Interfaces;
using SharedModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Core;

public class GetBloodSugarService: IGetBloodSugarService
{
    private const string BaseUri = "https://shareous1.dexcom.com/ShareWebServices/Services/";
    private const string AppId = "d89443d2-327c-4a6f-89e5-496bbb0317db";

    private readonly HttpClient _httpClient;
    private readonly string _username;
    private readonly string _password;

    public GetBloodSugarService(HttpClient httpClient, string username, string password)
    {
        _httpClient = httpClient;
        _username = username;
        _password = password;

        if (!_httpClient.DefaultRequestHeaders.Accept.Any(h => h.MediaType == "application/json"))
        {
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation(
            "User-Agent",
            "Dexcom Share/3.0.2.11 CFNetwork/711.2.23 Darwin/14.0.0");
    }

    public async Task<string?> GetLatestGlucoseJsonAsync(CancellationToken cancellationToken = default)
    {
        var sessionId = await LoginAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(sessionId))
            return null;

        var requestBody = new
        {
            sessionId,
            minutes = 1440,
            maxCount = 1
        };

        using var response = await _httpClient.PostAsync(
            $"{BaseUri}Publisher/ReadPublisherLatestGlucoseValues",
            JsonContent(requestBody),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    private async Task<string?> LoginAsync(CancellationToken cancellationToken)
    {
        var authBody = new
        {
            accountName = _username,
            password = _password,
            applicationId = AppId
        };

        using var authResponse = await _httpClient.PostAsync(
            $"{BaseUri}General/AuthenticatePublisherAccount",
            JsonContent(authBody),
            cancellationToken);

        if (!authResponse.IsSuccessStatusCode)
            return null;

        var authText = await authResponse.Content.ReadAsStringAsync(cancellationToken);
        var accountId = authText.Trim('"');

        if (string.IsNullOrWhiteSpace(accountId) ||
            accountId == "00000000-0000-0000-0000-000000000000")
        {
            return null;
        }

        var loginBody = new
        {
            accountId,
            password = _password,
            applicationId = AppId
        };

        using var loginResponse = await _httpClient.PostAsync(
            $"{BaseUri}General/LoginPublisherAccountById",
            JsonContent(loginBody),
            cancellationToken);

        if (!loginResponse.IsSuccessStatusCode)
            return null;

        var loginText = await loginResponse.Content.ReadAsStringAsync(cancellationToken);
        var sessionId = loginText.Trim('"');

        if (string.IsNullOrWhiteSpace(sessionId) ||
            sessionId == "00000000-0000-0000-0000-000000000000")
            return null;

        return sessionId;
    }

    private static StringContent JsonContent(object obj) =>
        new(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json");
}

