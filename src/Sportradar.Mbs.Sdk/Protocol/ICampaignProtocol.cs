using Sportradar.Mbs.Sdk.Entities.Request;
using Sportradar.Mbs.Sdk.Entities.Response;

namespace Sportradar.Mbs.Sdk.Protocol;

/// <summary>
/// Defines the contract for handling campaign-related protocol operations.
/// </summary>
public interface ICampaignProtocol
{
    /// <summary>
    /// Sends a campaign opt-in request.
    /// </summary>
    /// <param name="request">The campaign opt-in request to send.</param>
    /// <returns>The response indicating the status of the campaign opt-in.</returns>
    Task<CampaignOptinResponse> SendCampaignOptinAsync(CampaignOptinRequest request);

    /// <summary>
    /// Sends a campaign opt-out request.
    /// </summary>
    /// <param name="request">The campaign opt-out request to send.</param>
    /// <returns>The response indicating the status of the campaign opt-out.</returns>
    Task<CampaignOptoutResponse> SendCampaignOptoutAsync(CampaignOptoutRequest request);
}
