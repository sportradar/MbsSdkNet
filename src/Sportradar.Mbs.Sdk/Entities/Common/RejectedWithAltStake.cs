using Sportradar.Mbs.Sdk.Internal.Utils;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

public class RejectedWithAltStake
{

  [JsonPropertyName("serialVersionUID")]
  public long SerialVersionUID { get; set; }

  [JsonConverter(typeof(DecimalJsonConverter))]
  [JsonPropertyName("amount")]
  public decimal? Amount { get; set; }

  [JsonPropertyName("currency")]
  public String? Currency { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly RejectedWithAltStake instance = new RejectedWithAltStake();

    internal Builder()
    {
    }

    public RejectedWithAltStake Build()
    {
      return this.instance;
    }

    public Builder SetSerialVersionUID(long value)
    {
      this.instance.SerialVersionUID = value;
      return this;
    }

    public Builder SetAmount(decimal value)
    {
      this.instance.Amount = value;
      return this;
    }

    public Builder SetCurrency(String value)
    {
      this.instance.Currency = value;
      return this;
    }
  }
}
