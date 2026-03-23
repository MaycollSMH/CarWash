using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CarWash.Api.Common.Dtos.Invoices;
using CarWash.Api.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace CarWash.Api.Services;

public class YaloCobroClient : IYaloCobroClient
{
    private readonly HttpClient _httpClient;
    private readonly YaloCobroSettings _settings;
    private readonly ILogger<YaloCobroClient> _logger;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static readonly JsonSerializerOptions DeserializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public YaloCobroClient(
        HttpClient httpClient,
        IOptions<YaloCobroSettings> settings,
        ILogger<YaloCobroClient> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;

        if (!string.IsNullOrEmpty(_settings.BaseUrl))
        {
            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<YaloCobroInvoiceResponseDto> CreateInvoiceAsync(CreateYaloCobroInvoiceDto dto)
    {
        var json = JsonSerializer.Serialize(dto, SerializerOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _logger.LogInformation(
            "Calling Yalo Cobro API to create invoice for order {OrderNumber}",
            dto.OrderNumber);

        var response = await _httpClient.PostAsync("/api/invoices", content);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError(
                "Yalo Cobro API returned {StatusCode}: {Body}",
                (int)response.StatusCode, body);

            throw new HttpRequestException(
                $"Yalo Cobro API error {(int)response.StatusCode}: {body}",
                null,
                response.StatusCode);
        }

        var result = JsonSerializer.Deserialize<YaloCobroInvoiceResponseDto>(body, DeserializerOptions);

        if (result == null)
            throw new InvalidOperationException("Yalo Cobro API returned an empty response body.");

        _logger.LogInformation(
            "Invoice {InvoiceId} created by Yalo Cobro for order {OrderNumber}",
            result.InvoiceId, dto.OrderNumber);

        return result;
    }
}
