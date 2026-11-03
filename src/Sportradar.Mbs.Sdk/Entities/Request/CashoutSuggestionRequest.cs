using Sportradar.Mbs.Sdk.Entities.Common;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Request;

public class CashoutSuggestionRequest : ContentRequestBase
{

  [JsonInclude]
  [JsonPropertyName("type")]
  private string Type => "cashout-suggestion";

  [JsonPropertyName("sourceReqSignature")]
  public String? SourceReqSignature { get; set; }

  [JsonPropertyName("sourceReqType")]
  public CashoutSuggestionSourceReqType? SourceReqType { get; set; }

  [JsonPropertyName("cashout")]
  public CashoutRequest? Cashout { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly CashoutSuggestionRequest instance = new CashoutSuggestionRequest();

    internal Builder()
    {
    }

    public CashoutSuggestionRequest Build()
    {
      return this.instance;
    }

    public Builder SetSourceReqSignature(String value)
    {
      this.instance.SourceReqSignature = value;
      return this;
    }

    public Builder SetSourceReqType(CashoutSuggestionSourceReqType value)
    {
      this.instance.SourceReqType = value;
      return this;
    }

    public Builder SetCashout(CashoutRequest value)
    {
      this.instance.Cashout = value;
      return this;
    }
  }
}
