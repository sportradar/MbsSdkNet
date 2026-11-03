using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

public class SelfExclusion
{

  [JsonPropertyName("timestampUtc")]
  public long? TimestampUtc { get; set; }

  [JsonPropertyName("status")]
  public SelfExclusionStatus? Status { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly SelfExclusion instance = new SelfExclusion();

    internal Builder()
    {
    }

    public SelfExclusion Build()
    {
      return this.instance;
    }

    public Builder SetTimestampUtc(long value)
    {
      this.instance.TimestampUtc = value;
      return this;
    }

    public Builder SetStatus(SelfExclusionStatus value)
    {
      this.instance.Status = value;
      return this;
    }
  }
}
