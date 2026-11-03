using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

[JsonConverter(typeof(CashoutSuggestionSourceReqTypeJsonConverter))]
public enum CashoutSuggestionSourceReqType {
  NONE,
  AUTO_CASHOUT,
  CASHOUT_BUILD_SUBSCRIPTION
}

public class CashoutSuggestionSourceReqTypeJsonConverter : JsonConverter<CashoutSuggestionSourceReqType> {

  public override CashoutSuggestionSourceReqType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "NONE" => CashoutSuggestionSourceReqType.NONE,
      "AUTO_CASHOUT" => CashoutSuggestionSourceReqType.AUTO_CASHOUT,
      "CASHOUT_BUILD_SUBSCRIPTION" => CashoutSuggestionSourceReqType.CASHOUT_BUILD_SUBSCRIPTION,
      _ => throw new JsonException("Unknown type of CashoutSuggestionSourceReqType: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, CashoutSuggestionSourceReqType value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      CashoutSuggestionSourceReqType.NONE => "NONE",
      CashoutSuggestionSourceReqType.AUTO_CASHOUT => "AUTO_CASHOUT",
      CashoutSuggestionSourceReqType.CASHOUT_BUILD_SUBSCRIPTION => "CASHOUT_BUILD_SUBSCRIPTION",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
