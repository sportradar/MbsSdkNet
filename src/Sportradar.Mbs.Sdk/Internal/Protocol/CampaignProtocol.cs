using Sportradar.Mbs.Sdk.Entities.Request;
using Sportradar.Mbs.Sdk.Entities.Response;
using Sportradar.Mbs.Sdk.Protocol;

namespace Sportradar.Mbs.Sdk.Internal.Protocol;

internal class CampaignProtocol : ICampaignProtocol
{
    private readonly long _operatorId;
    private readonly ProtocolEngine _engine;

    internal CampaignProtocol(long operatorId, ProtocolEngine engine)
    {
        _operatorId = operatorId;
        _engine = engine;
    }

    /// <summary>
    /// Sends a campaign opt-in request.
    /// </summary>
    /// <param name="request">The campaign opt-in request to send.</param>
    /// <returns>The response indicating the status of the campaign opt-in.</returns>
    public async Task<CampaignOptinResponse> SendCampaignOptinAsync(CampaignOptinRequest request)
    {
        return await _engine.ProcessRequestAsync<CampaignOptinResponse>(
            _operatorId, "campaign-optin", request).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a campaign opt-out request.
    /// </summary>
    /// <param name="request">The campaign opt-out request to send.</param>
    /// <returns>The response indicating the status of the campaign opt-out.</returns>
    public async Task<CampaignOptoutResponse> SendCampaignOptoutAsync(CampaignOptoutRequest request)
    {
        return await _engine.ProcessRequestAsync<CampaignOptoutResponse>(
            _operatorId, "campaign-optout", request).ConfigureAwait(false);
    }
}
