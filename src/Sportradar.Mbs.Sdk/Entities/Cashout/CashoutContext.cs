using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Cashout;

public class CashoutContext
{

  [JsonPropertyName("autoAcceptChange")]
  public AutoAcceptChange? AutoAcceptChange { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly CashoutContext instance = new CashoutContext();

    internal Builder()
    {
    }

    public CashoutContext Build()
    {
      return this.instance;
    }

    public Builder SetAutoAcceptChange(AutoAcceptChange value)
    {
      this.instance.AutoAcceptChange = value;
      return this;
    }
  }
}
