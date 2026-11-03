using Sportradar.Mbs.Sdk.Entities.Odds;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Selection;

public class ThirdPartyProvider1Selection : SelectionBase
{

  [JsonInclude]
  [JsonPropertyName("type")]
  private string Type => "3rd-party-provider-1";

  [JsonPropertyName("sequenceNo")]
  public String? SequenceNo { get; set; }

  [JsonPropertyName("selectionId")]
  public String? SelectionId { get; set; }

  [JsonPropertyName("fixtureId")]
  public String? FixtureId { get; set; }

  [JsonPropertyName("odds")]
  public OddsBase? Odds { get; set; }

  [JsonPropertyName("inPlay")]
  public bool InPlay { get; set; }

  [JsonPropertyName("marketId")]
  public String? MarketId { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly ThirdPartyProvider1Selection instance = new ThirdPartyProvider1Selection();

    internal Builder()
    {
    }

    public ThirdPartyProvider1Selection Build()
    {
      return this.instance;
    }

    public Builder SetSequenceNo(String value)
    {
      this.instance.SequenceNo = value;
      return this;
    }

    public Builder SetSelectionId(String value)
    {
      this.instance.SelectionId = value;
      return this;
    }

    public Builder SetFixtureId(String value)
    {
      this.instance.FixtureId = value;
      return this;
    }

    public Builder SetOdds(OddsBase value)
    {
      this.instance.Odds = value;
      return this;
    }

    public Builder SetInPlay(bool value)
    {
      this.instance.InPlay = value;
      return this;
    }

    public Builder SetMarketId(String value)
    {
      this.instance.MarketId = value;
      return this;
    }
  }
}
