using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

public class AccountDetails
{

  [JsonPropertyName("kyc")]
  public KycDetails? Kyc { get; set; }

  [JsonPropertyName("countryCode")]
  public String? CountryCode { get; set; }

  [JsonPropertyName("loyalty")]
  public LoyaltyDetails? Loyalty { get; set; }

  [JsonPropertyName("selfExclusion")]
  public SelfExclusion? SelfExclusion { get; set; }

  [JsonPropertyName("vip")]
  public VipDetails? Vip { get; set; }

  [JsonPropertyName("currencyCode")]
  public String? CurrencyCode { get; set; }

  public static Builder NewBuilder()
  {
    return new Builder();
  }

  public class Builder
  {
    private readonly AccountDetails instance = new AccountDetails();

    internal Builder()
    {
    }

    public AccountDetails Build()
    {
      return this.instance;
    }

    public Builder SetKyc(KycDetails value)
    {
      this.instance.Kyc = value;
      return this;
    }

    public Builder SetCountryCode(String value)
    {
      this.instance.CountryCode = value;
      return this;
    }

    public Builder SetLoyalty(LoyaltyDetails value)
    {
      this.instance.Loyalty = value;
      return this;
    }

    public Builder SetSelfExclusion(SelfExclusion value)
    {
      this.instance.SelfExclusion = value;
      return this;
    }

    public Builder SetVip(VipDetails value)
    {
      this.instance.Vip = value;
      return this;
    }

    public Builder SetCurrencyCode(String value)
    {
      this.instance.CurrencyCode = value;
      return this;
    }
  }
}
