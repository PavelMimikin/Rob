using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Clan;

public class ClanLogTypeDescription : EnumItem
{
	private static readonly Enum<ClanLogTypeDescription> _enum;

	public static ReadOnlyEnum<ClanLogTypeDescription> Enum => null;

	public static ClanLogTypeDescription AddCoins { get; }

	public static ClanLogTypeDescription ClanJoin { get; }

	public static ClanLogTypeDescription ClanLeave { get; }

	public static ClanLogTypeDescription ClanKick { get; }

	public static ClanLogTypeDescription ClanChangeRank { get; }

	public static ClanLogTypeDescription AddObjectBet { get; }

	public static ClanLogTypeDescription RemoveObjectBet { get; }

	public static ClanLogTypeDescription ObjectBetWin { get; }

	public static ClanLogTypeDescription ObjectBetLose { get; }

	public static ClanLogTypeDescription ObjectAppointmentWin { get; }

	public static ClanLogTypeDescription AddOwnedClanConquestObjectByAppointmentWin { get; }

	public static ClanLogTypeDescription ObjectAppointmentLose { get; }

	public static ClanLogTypeDescription RemoveOwnedClanConquestObjectByAppointmentLose { get; }

	public static ClanLogTypeDescription AddOwnedClanConquestObjectByBetWin { get; }

	public static ClanLogTypeDescription AddSectorBet { get; }

	public static ClanLogTypeDescription RemoveSectorBet { get; }

	public static ClanLogTypeDescription SectorBetWin { get; }

	public static ClanLogTypeDescription SectorBetLose { get; }

	public static ClanLogTypeDescription SectorAppointmentWin { get; }

	public static ClanLogTypeDescription AddOwnedClanConquestSectorByAppointmentWin { get; }

	public static ClanLogTypeDescription SectorAppointmentLose { get; }

	public static ClanLogTypeDescription RemoveOwnedClanConquestSectorByAppointmentLose { get; }

	public static ClanLogTypeDescription AddOwnedClanConquestSectorByBetWin { get; }

	public static ClanLogTypeDescription MemberPlotAlarm { get; }

	private ClanLogTypeDescription(string id)
		: base(null, 0)
	{
	}
}
