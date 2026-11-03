using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

[JsonConverter(typeof(VipStatusJsonConverter))]
public enum VipStatus {
  NOT_VIP,
  ACTIVE,
  SUSPENDED,
  REVOKED
}

public class VipStatusJsonConverter : JsonConverter<VipStatus> {

  public override VipStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "not-vip" => VipStatus.NOT_VIP,
      "active" => VipStatus.ACTIVE,
      "suspended" => VipStatus.SUSPENDED,
      "revoked" => VipStatus.REVOKED,
      _ => throw new JsonException("Unknown type of VipStatus: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, VipStatus value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      VipStatus.NOT_VIP => "not-vip",
      VipStatus.ACTIVE => "active",
      VipStatus.SUSPENDED => "suspended",
      VipStatus.REVOKED => "revoked",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
