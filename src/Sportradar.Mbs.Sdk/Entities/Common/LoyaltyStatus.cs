using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

[JsonConverter(typeof(LoyaltyStatusJsonConverter))]
public enum LoyaltyStatus {
  INACTIVE,
  ACTIVE,
  SUSPENDED
}

public class LoyaltyStatusJsonConverter : JsonConverter<LoyaltyStatus> {

  public override LoyaltyStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "inactive" => LoyaltyStatus.INACTIVE,
      "active" => LoyaltyStatus.ACTIVE,
      "suspended" => LoyaltyStatus.SUSPENDED,
      _ => throw new JsonException("Unknown type of LoyaltyStatus: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, LoyaltyStatus value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      LoyaltyStatus.INACTIVE => "inactive",
      LoyaltyStatus.ACTIVE => "active",
      LoyaltyStatus.SUSPENDED => "suspended",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
