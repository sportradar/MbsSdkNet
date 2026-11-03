using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Stake;

[JsonConverter(typeof(StakeTypeJsonConverter))]
public enum StakeType {
  CASH,
  BONUS,
  FREE,
  FREE_CASH,
  FREE_ROLLOVER
}

public class StakeTypeJsonConverter : JsonConverter<StakeType> {

  public override StakeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "cash" => StakeType.CASH,
      "bonus" => StakeType.BONUS,
      "free" => StakeType.FREE,
      "free-cash" => StakeType.FREE_CASH,
      "free-rollover" => StakeType.FREE_ROLLOVER,
      _ => throw new JsonException("Unknown type of StakeType: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, StakeType value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      StakeType.CASH => "cash",
      StakeType.BONUS => "bonus",
      StakeType.FREE => "free",
      StakeType.FREE_CASH => "free-cash",
      StakeType.FREE_ROLLOVER => "free-rollover",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
