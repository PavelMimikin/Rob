using Game.Global.Clan.Model;
using Game.Global.Party;
using Models.Models.BattleCharacter;
using Models.Models.CharacterSlotsModel;
using Models.Models.RegionUserBattleRoom;
using Models.References.Battle;

namespace Game.Battle
{
	public class AimTargetModel
	{
		public enum Type
		{
			Undefined = 0,
			VigilantNpc = 1,
			SecurityCamera = 2,
			BattleCharacter = 3
		}

		public enum DangerousLevel
		{
			Neutral = 0,
			Friendly = 1,
			Dangerous = 2
		}

		public bool HasTarget
		{
			get
			{
				return false;
			}
		}

		public int CharacterId { get; private set; }

		public Type TargetType { get; private set; }

		public bool HasOverlayTarget
		{
			get
			{
				return false;
			}
		}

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
}
