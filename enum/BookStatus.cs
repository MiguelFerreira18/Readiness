
using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter<BookStatus>))]
public enum BookStatus
{
    Wish,    // Desejo
    ToRead,  // Para ler
    Read     // Lido
}
