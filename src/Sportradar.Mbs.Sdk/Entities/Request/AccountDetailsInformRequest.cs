using Sportradar.Mbs.Sdk.Entities.Common;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Request;

public class AccountDetailsInformRequest : ContentRequestBase
{

  [JsonInclude]
  [JsonPropertyName("type")]
  private string Type => "account-details-inform";

  [JsonPropertyName("endCustomer")]
  public EndCustomer? EndCustomer { get; set; }

  [JsonPropertyName("account")]
  public AccountDetails? Account { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly AccountDetailsInformRequest instance = new AccountDetailsInformRequest();

    internal Builder()
    {
    }

    public AccountDetailsInformRequest Build()
    {
      return this.instance;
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
  }
}
