using System.Runtime.CompilerServices;

using System.Text.Json;

using System.Text.Json.Serialization;

namespace MicroNamaa.Application.Common;

/// <summary>
/// Reads JSON null as the default value (0 or false) for number and true/false fields that cannot be empty,
/// so a frontend that sends "pointsToRedeem": null gets the same result as leaving the field out.
/// </summary>
public sealed class NullAsDefaultConverterFactory : JsonConverterFactory
{
    private static readonly HashSet<Type> Types = [typeof(int), typeof(long), typeof(short), typeof(decimal), typeof(double), typeof(float), typeof(bool)];

    public override bool CanConvert(Type typeToConvert) => Types.Contains(typeToConvert);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(typeof(NullAsDefaultConverter<>).MakeGenericType(typeToConvert))!;

    private sealed class NullAsDefaultConverter<T> : JsonConverter<T> where T : struct
    {
        public override bool HandleNull => true;

        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            reader.TokenType == JsonTokenType.Null ? default : JsonSerializer.Deserialize<T>(ref reader, Plain(options));

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) => JsonSerializer.Serialize(writer, value, Plain(options));

        /// <summary>The same options without this factory, so the value itself is read the normal way.</summary>
        private static JsonSerializerOptions Plain(JsonSerializerOptions options)
        {
            if (PlainOptions.TryGetValue(options, out var plain))
            {
                return plain;
            }

            plain = new JsonSerializerOptions(options);

            plain.Converters.Remove(plain.Converters.First(converter => converter is NullAsDefaultConverterFactory));

            PlainOptions.AddOrUpdate(options, plain);

            return plain;
        }
    }

    private static readonly ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions> PlainOptions = [];
}
