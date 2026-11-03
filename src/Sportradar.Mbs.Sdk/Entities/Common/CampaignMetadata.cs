using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

public class CampaignMetadata
{

  [JsonPropertyName("campaignId")]
  public String? CampaignId { get; set; }

  [JsonPropertyName("triggeringType")]
  public String? TriggeringType { get; set; }

  [JsonPropertyName("name")]
  public String? Name { get; set; }

  [JsonPropertyName("type")]
  public String? Type { get; set; }

  [JsonPropertyName("status")]
  public String? Status { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly CampaignMetadata instance = new CampaignMetadata();

    internal Builder()
    {
    }

    public CampaignMetadata Build()
    {
      return this.instance;
    }

    public Builder SetCampaignId(String value)
    {
      this.instance.CampaignId = value;
      return this;
    }

    public Builder SetTriggeringType(String value)
    {
      this.instance.TriggeringType = value;
      return this;
    }

    public Builder SetName(String value)
    {
      this.instance.Name = value;
      return this;
    }

    public Builder SetType(String value)
    {
      this.instance.Type = value;
      return this;
    }

    public Builder SetStatus(String value)
    {
      this.instance.Status = value;
      return this;
    }
  }
}
