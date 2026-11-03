using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

public class LoyaltyDetails
{

  [JsonPropertyName("tier")]
  public int? Tier { get; set; }

  [JsonPropertyName("status")]
  public LoyaltyStatus? Status { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly LoyaltyDetails instance = new LoyaltyDetails();

    internal Builder()
    {
    }

    public LoyaltyDetails Build()
    {
      return this.instance;
    }

    public Builder SetTier(int value)
    {
      this.instance.Tier = value;
      return this;
    }

    public Builder SetStatus(LoyaltyStatus value)
    {
      this.instance.Status = value;
      return this;
    }
  }
}
