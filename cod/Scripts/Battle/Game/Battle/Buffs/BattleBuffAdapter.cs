using Game.Battle.EntityModel.Player;
using Game.Global.Chat;
using Game.Global.Codex;
using Models.Models.BattleCharacter;
using Models.Models.RobberAuthority;
using Models.References;
using Models.References.Battle;

namespace Game.Battle.Buffs
{
	public class BattleBuffAdapter : IBuffAdapter
	{
		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly ChatRestrictionModel _chatRestrictionModel;

		private PlotSlotDescription _plotSlot;

		public BattleBuffAdapter(BattleModel battleModel, ChatRestrictionModel chatRestrictionModel)
		{
		}

		public bool IsActiveBuff(CodexBuffsDescription codexBuffsDescription)
		{
			return false;
		}

		public static CodexBuffsDescription GetState(PlayerRoleDescription role)
		{
			return null;
		}

		private bool IsSellingCargoBonus(bool hasAuthority, RobberAuthorityModel robberAuthorityModel)
		{
			return false;
		}

		private bool IsSellingItemBonus(bool hasAuthority, BattleCharacterModel battleCharacterModel)
		{
			return false;
		}

		private bool IsKnockout(BattleCharacterModel serverModel)
		{
			return false;
		}

		private bool InPlayerInsideEnemyPlot(PlayerEntityModel player)
		{
			return false;
		}
	}
}
