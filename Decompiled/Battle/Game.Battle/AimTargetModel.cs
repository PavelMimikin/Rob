using Game.Global.Clan.Model;
using Game.Global.Party;
using Models.Models.BattleCharacter;
using Models.Models.CharacterSlotsModel;
using Models.Models.RegionUserBattleRoom;
using Models.References.Battle;

namespace Game.Battle;

public class AimTargetModel
{
	public enum Type
	{
		Undefined,
		VigilantNpc,
		SecurityCamera,
		BattleCharacter
	}

	public enum DangerousLevel
	{
		Neutral,
		Friendly,
		Dangerous
	}

	public bool HasTarget => false;

	public int CharacterId { get; private set; }

	public Type TargetType { get; private set; }

	public bool HasOverlayTarget => false;

	public int OverlayId { get; private set; }

	public void SetTarget(int characterEntityId)
	{
	}

	public void SetTarget(Type targetType)
	{
	}

	public void SetOverlayTarget(int characterEntityId)
	{
	}

	public void Clear()
	{
	}

	public static DangerousLevel GetDangerousLevelBasedOnRoles(ICharacterSlotsModel characterSlotsModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, PlayerRoleDescription playerRole, BattleCharacterModel aimTargetCharacter, ClanModel clanModel, PartyModel partyModel, RegionUserBattleRoomModel battleRoomModel)
	{
		return DangerousLevel.Neutral;
	}
}
