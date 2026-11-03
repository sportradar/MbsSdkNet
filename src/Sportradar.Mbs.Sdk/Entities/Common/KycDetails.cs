using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

public class KycDetails
{

  [JsonPropertyName("timestampUtc")]
  public long? TimestampUtc { get; set; }

  [JsonPropertyName("status")]
  public KycStatus? Status { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly KycDetails instance = new KycDetails();

    internal Builder()
    {
    }

    public KycDetails Build()
    {
      return this.instance;
    }

    public Builder SetTimestampUtc(long value)
    {
      this.instance.TimestampUtc = value;
      return this;
    }

    public Builder SetStatus(KycStatus value)
    {
      this.instance.Status = value;
      return this;
    }
  }
}
