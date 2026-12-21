using Soenneker.Twilio.Lookups.Abstract;
using Soenneker.Twilio.OpenApiClient.Models;
using Soenneker.Twilio.OpenApiClientUtil.Abstract;
using System;
using System.Threading;
using System.Threading.Tasks;
using Soenneker.Extensions.Task;
using Soenneker.Twilio.OpenApiClient;
using Soenneker.Twilio.OpenApiClient.Twilio_lookups_v1.V1.PhoneNumbers.Item;

namespace Soenneker.Twilio.Lookups;

/// <inheritdoc cref="ITwilioLookupsUtil" />
public sealed class TwilioLookupsUtil : ITwilioLookupsUtil
{
    private const string _lookupsBaseUrl = "https://lookups.twilio.com/v1/PhoneNumbers/";

    private readonly ITwilioOpenApiClientUtil _twilioOpenApiClientUtil;

    public TwilioLookupsUtil(ITwilioOpenApiClientUtil twilioOpenApiClientUtil)
    {
        _twilioOpenApiClientUtil = twilioOpenApiClientUtil;
    }

    public async ValueTask<LookupsV1PhoneNumber?> GetPhoneNumber(string phoneNumber, string[]? types = null, string[]? addOns = null, string? countryCode = null,
        string? addOnsData = null, CancellationToken cancellationToken = default)
    {
        TwilioOpenApiClient client = await _twilioOpenApiClientUtil.Get(cancellationToken);

        var rawUrl = $"{_lookupsBaseUrl}{Uri.EscapeDataString(phoneNumber)}";

        var endpoint = client.Twilio_lookups_v1.V1.PhoneNumbers[phoneNumber].WithUrl(rawUrl);
        if (types is null && addOns is null && countryCode is null && addOnsData is null)
            return await endpoint.GetAsync(cancellationToken: cancellationToken).NoSync();

        return await GetFiltered(endpoint, types, addOns, countryCode, addOnsData, cancellationToken).NoSync();
    }

    private static Task<LookupsV1PhoneNumber?> GetFiltered(WithPhoneNumberItemRequestBuilder endpoint, string[]? types,
        string[]? addOns, string? countryCode, string? addOnsData, CancellationToken cancellationToken)
    {
        return endpoint.GetAsync(config =>
        {
            config.QueryParameters.AddOns = addOns;
            config.QueryParameters.AddOnsData = addOnsData;
            config.QueryParameters.CountryCode = countryCode;
            config.QueryParameters.Type = types;
        }, cancellationToken);
    }
}
