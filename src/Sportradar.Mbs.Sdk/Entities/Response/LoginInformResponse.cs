using Sportradar.Mbs.Sdk.Entities.Common;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Response;

public class LoginInformResponse : ContentResponseBase
{

  [JsonInclude]
  [JsonPropertyName("type")]
  private string Type => "login-inform-reply";

  [JsonPropertyName("code")]
  public int Code { get; set; }

  [JsonPropertyName("signature")]
  public String? Signature { get; set; }

  [JsonPropertyName("campaignMetadata")]
  public CampaignMetadata[]? CampaignMetadata { get; set; }

  [JsonPropertyName("message")]
  public String? Message { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly LoginInformResponse instance = new LoginInformResponse();

    internal Builder()
    {
    }

    public LoginInformResponse Build()
    {
      return this.instance;
    }

    public Builder SetCode(int value)
    {
      this.instance.Code = value;
      return this;
    }

    public Builder SetSignature(String value)
    {
      this.instance.Signature = value;
      return this;
    }

    public Builder SetCampaignMetadata(params CampaignMetadata[] value)
    {
      this.instance.CampaignMetadata = value;
      return this;
    }

    public Builder SetCampaignMetadata<T>(IList<T> value) where T : CampaignMetadata
    {
      CampaignMetadata[] arr = value.ToArray();
      return SetCampaignMetadata(arr);
    }

    public Builder SetMessage(String value)
    {
      this.instance.Message = value;
      return this;
    }
  }
}
