using System.Text.Json.Serialization;

namespace Analytics.ClientEvents
{
	[JsonConverter(typeof(JsonStringEnumConverter<ClientEventTag>))]
	public enum ClientEventTag
	{
		[JsonStringEnumMemberName("authority_screen")]
		ReputationScreen = 0,
		[JsonStringEnumMemberName("customization_screen")]
		CustomizationScreen = 1,
		[JsonStringEnumMemberName("season")]
		Season = 2,
		[JsonStringEnumMemberName("packs")]
		Packs = 3,
		[JsonStringEnumMemberName("character")]
		Character = 4,
		[JsonStringEnumMemberName("vehicle")]
		Vehicle = 5,
		[JsonStringEnumMemberName("weapon")]
		Weapon = 6,
		[JsonStringEnumMemberName("bcoin")]
		Bcoin = 7,
		[JsonStringEnumMemberName("supplies")]
		Supplies = 8,
		[JsonStringEnumMemberName("settlement")]
		Settlement = 9,
		[JsonStringEnumMemberName("party")]
		Party = 10,
		[JsonStringEnumMemberName("clan")]
		Clan = 11,
		[JsonStringEnumMemberName("mail")]
		Mail = 12,
		[JsonStringEnumMemberName("codex")]
		Codex = 13,
		[JsonStringEnumMemberName("settings")]
		Settings = 14,
		[JsonStringEnumMemberName("social")]
		Social = 15,
		[JsonStringEnumMemberName("road_map")]
		RoadMap = 16,
		[JsonStringEnumMemberName("leave_realm")]
		LeaveRealm = 17
	}
}
