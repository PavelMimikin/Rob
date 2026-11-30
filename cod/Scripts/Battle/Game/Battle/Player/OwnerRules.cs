using Game.Global;
using Game.Global.Clan.Model;
using Models.Models.WorldEntities;
using Models.References;

namespace Game.Battle.Player
{
	public static class OwnerRules
	{
		public enum OwnerStatus
		{
			Public = 0,
			SelfOwner = 1,
			PartyMemberOwner = 2,
			EnemyOwner = 3
		}

		public static bool IsOwnedByPlayerOrHisPartyMember(int entityId, GlobalModel globalModel, BattleModel battleModel)
		{
			return false;
		}

		public static bool IsFriendlyPublicId(long ownerPublicId, GlobalModel globalModel)
		{
			return false;
		}

		public static bool IsOwnedByPlayerOrHisPartyMemberOrNeutral(int entityId, BattleModel battleModel)
		{
			return false;
		}

		public static OwnerStatus GetOwnerStatus(int entityId, BattleModel battleModel)
		{
			return OwnerStatus.Public;
		}

		public static bool IsOwnedByPlayer(int playerId, BattleModel battleModel, PlotSlotDescription plotSlotDescription)
		{
			return false;
		}

		public static bool IsClanBattleAndPlayerInSameClan(int entityId, BattleModeDescription battleMode, ClanModel clanModel, WorldEntitiesModel worldEntitiesModel)
		{
			return false;
		}

		public static bool TryGetOwnerPublicId(int entityId, WorldEntitiesModel worldEntitiesModel, out long ownerPublicId)
		{
			ownerPublicId = default(long);
			return false;
		}
	}
}
