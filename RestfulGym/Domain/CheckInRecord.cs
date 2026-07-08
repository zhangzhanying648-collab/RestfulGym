using System.Text.Json.Serialization;

namespace RestfulGym.Domain;

public record CheckInRecord
{
    [property:JsonPropertyName("id")] public string Id;

    [property:JsonPropertyName("memberId")]
    public string MemberId;
    [property:JsonPropertyName("gymLocation")] public string GymLocation;
    [property:JsonPropertyName("checkInDate")] public DateTime CheckInDate;
    [property:JsonPropertyName("deviceType")] public string DeviceType;
}