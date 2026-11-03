using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

public class VipDetails
{

  [JsonPropertyName("tier")]
  public int? Tier { get; set; }

  [JsonPropertyName("status")]
  public VipStatus? Status { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly VipDetails instance = new VipDetails();

    internal Builder()
    {
    }

    public VipDetails Build()
    {
      return this.instance;
    }

    public Builder SetTier(int value)
    {
      this.instance.Tier = value;
      return this;
    }

    public Builder SetStatus(VipStatus value)
    {
      this.instance.Status = value;
      return this;
    }
  }
}
