using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.ClanBattle;

public class ClanBattlePhaseDescription : EnumItem
{
	private static readonly Enum<ClanBattlePhaseDescription> _enum;

	public static ReadOnlyEnum<ClanBattlePhaseDescription> Enum => null;

	public bool IsTeamZonesBlocked { get; }

	public bool IsFlagCaptureActive { get; }

	public bool IsEndWhenTeamKilled { get; }

	public bool UpdateCharacterLeaveStateOnRemove { get; }

	public bool CanKickCharacter => false;

	public bool CanCharacterEnter => false;

	public bool CanCharacterLeave => false;

	public bool IsPreparation => false;

	public bool HasNextPhase => false;

	public ClanBattlePhaseDescription NextPhase => null;

	public static ClanBattlePhaseDescription Preparation { get; }

	public static ClanBattlePhaseDescription Process { get; }

	public static ClanBattlePhaseDescription Completion { get; }

	private ClanBattlePhaseDescription(string id, bool isTeamZonesBlocked, bool isFlagCaptureActive, bool isEndWhenTeamKilled, bool updateCharacterLeaveStateOnRemove)
		: base(null, 0)
	{
	}
}
