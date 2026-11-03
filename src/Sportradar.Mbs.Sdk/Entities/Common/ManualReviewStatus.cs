using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Common;

[JsonConverter(typeof(ManualReviewStatusJsonConverter))]
public enum ManualReviewStatus {
  PENDING,
  REJECTED,
  REJECTED_ALT,
  ACCEPTED
}

public class ManualReviewStatusJsonConverter : JsonConverter<ManualReviewStatus> {

  public override ManualReviewStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "pending" => ManualReviewStatus.PENDING,
      "rejected" => ManualReviewStatus.REJECTED,
      "rejected-with-alt-stake" => ManualReviewStatus.REJECTED_ALT,
      "accepted" => ManualReviewStatus.ACCEPTED,
      _ => throw new JsonException("Unknown type of ManualReviewStatus: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, ManualReviewStatus value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      ManualReviewStatus.PENDING => "pending",
      ManualReviewStatus.REJECTED => "rejected",
      ManualReviewStatus.REJECTED_ALT => "rejected-with-alt-stake",
      ManualReviewStatus.ACCEPTED => "accepted",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
