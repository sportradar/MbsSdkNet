using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

[JsonConverter(typeof(KycStatusJsonConverter))]
public enum KycStatus {
  NOT_STARTED,
  PENDING,
  VERIFIED,
  FAILED,
  EXPIRED
}

public class KycStatusJsonConverter : JsonConverter<KycStatus> {

  public override KycStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "not-started" => KycStatus.NOT_STARTED,
      "pending" => KycStatus.PENDING,
      "verified" => KycStatus.VERIFIED,
      "failed" => KycStatus.FAILED,
      "expired" => KycStatus.EXPIRED,
      _ => throw new JsonException("Unknown type of KycStatus: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, KycStatus value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      KycStatus.NOT_STARTED => "not-started",
      KycStatus.PENDING => "pending",
      KycStatus.VERIFIED => "verified",
      KycStatus.FAILED => "failed",
      KycStatus.EXPIRED => "expired",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
