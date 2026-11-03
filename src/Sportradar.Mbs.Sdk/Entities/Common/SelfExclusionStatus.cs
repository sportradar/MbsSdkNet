using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

[JsonConverter(typeof(SelfExclusionStatusJsonConverter))]
public enum SelfExclusionStatus {
  INACTIVE,
  ACTIVE,
  EXPIRED,
  REVOKED
}

public class SelfExclusionStatusJsonConverter : JsonConverter<SelfExclusionStatus> {

  public override SelfExclusionStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "inactive" => SelfExclusionStatus.INACTIVE,
      "active" => SelfExclusionStatus.ACTIVE,
      "expired" => SelfExclusionStatus.EXPIRED,
      "revoked" => SelfExclusionStatus.REVOKED,
      _ => throw new JsonException("Unknown type of SelfExclusionStatus: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, SelfExclusionStatus value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      SelfExclusionStatus.INACTIVE => "inactive",
      SelfExclusionStatus.ACTIVE => "active",
      SelfExclusionStatus.EXPIRED => "expired",
      SelfExclusionStatus.REVOKED => "revoked",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
