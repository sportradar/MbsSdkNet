using Sportradar.Mbs.Sdk.Entities.Channel;
using Sportradar.Mbs.Sdk.Entities.Common;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Request;

public class RegistrationInformRequest : ContentRequestBase
{

  [JsonInclude]
  [JsonPropertyName("type")]
  private string Type => "registration-inform";

  [JsonPropertyName("channel")]
  public ChannelBase? Channel { get; set; }

  [JsonPropertyName("endCustomer")]
  public EndCustomer? EndCustomer { get; set; }

  [JsonPropertyName("account")]
  public AccountDetails? Account { get; set; }

  [JsonPropertyName("registrationTimestampUtc")]
  public long RegistrationTimestampUtc { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly RegistrationInformRequest instance = new RegistrationInformRequest();

    internal Builder()
    {
    }

    public RegistrationInformRequest Build()
    {
      return this.instance;
    }

    public Builder SetChannel(ChannelBase value)
    {
      this.instance.Channel = value;
      return this;
    }

    public Builder SetEndCustomer(EndCustomer value)
    {
      this.instance.EndCustomer = value;
      return this;
    }

    public Builder SetAccount(AccountDetails value)
    {
      this.instance.Account = value;
      return this;
    }

    public Builder SetRegistrationTimestampUtc(long value)
    {
      this.instance.RegistrationTimestampUtc = value;
      return this;
    }
  }
}
