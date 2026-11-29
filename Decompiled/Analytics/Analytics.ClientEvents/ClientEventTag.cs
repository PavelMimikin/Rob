using System.Text.Json.Serialization;

namespace Analytics.ClientEvents;

[JsonConverter(typeof(JsonStringEnumConverter<ClientEventTag>))]
public enum ClientEventTag
{
	[JsonStringEnumMemberName("authority_screen")]
	ReputationScreen,
	[JsonStringEnumMemberName("customization_screen")]
	CustomizationScreen,
	[JsonStringEnumMemberName("season")]
	Season,
	[JsonStringEnumMemberName("packs")]
	Packs,
	[JsonStringEnumMemberName("character")]
	Character,
	[JsonStringEnumMemberName("vehicle")]
	Vehicle,
	[JsonStringEnumMemberName("weapon")]
	Weapon,
	[JsonStringEnumMemberName("bcoin")]
	Bcoin,
	[JsonStringEnumMemberName("supplies")]
	Supplies,
	[JsonStringEnumMemberName("settlement")]
	Settlement,
	[JsonStringEnumMemberName("party")]
	Party,
	[JsonStringEnumMemberName("clan")]
	Clan,
	[JsonStringEnumMemberName("mail")]
	Mail,
	[JsonStringEnumMemberName("codex")]
	Codex,
	[JsonStringEnumMemberName("settings")]
	Settings,
	[JsonStringEnumMemberName("social")]
	Social,
	[JsonStringEnumMemberName("road_map")]
	RoadMap,
	[JsonStringEnumMemberName("leave_realm")]
	LeaveRealm
}
