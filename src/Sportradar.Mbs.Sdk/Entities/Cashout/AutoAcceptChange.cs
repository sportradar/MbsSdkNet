using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sportradar.Mbs.Sdk.Entities.Cashout;

[JsonConverter(typeof(AutoAcceptChangeJsonConverter))]
public enum AutoAcceptChange {
  NOT_SET,
  ANY,
  HIGHER,
  NONE
}

public class AutoAcceptChangeJsonConverter : JsonConverter<AutoAcceptChange> {

  public override AutoAcceptChange Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    var jsonVal = reader.GetString();
    return jsonVal switch
    {
      "not-set" => AutoAcceptChange.NOT_SET,
      "any" => AutoAcceptChange.ANY,
      "higher" => AutoAcceptChange.HIGHER,
      "none" => AutoAcceptChange.NONE,
      _ => throw new JsonException("Unknown type of AutoAcceptChange: " + jsonVal)
    };
  }

  public override void Write(Utf8JsonWriter writer, AutoAcceptChange value, JsonSerializerOptions options)
  {
    string jsonVal = value switch
    {
      AutoAcceptChange.NOT_SET => "not-set",
      AutoAcceptChange.ANY => "any",
      AutoAcceptChange.HIGHER => "higher",
      AutoAcceptChange.NONE => "none",
      _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
    writer.WriteStringValue(jsonVal);
  }

}
