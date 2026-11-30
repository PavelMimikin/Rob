using Framework.Core.Collections;
using Models.Models.InteractEntity;
using Models.Models.LootNode;
using Models.Models.PositionModel;
using Models.Models.ProlongedInteraction;
using Models.References.Battle;

namespace Models.Utils.Extensions
{
	public static class TakeLootNodeExtensions
	{
		public static bool CanLoot(LootNodeModel lootNodeModel, PlayerRoleDescription role)
		{
			return false;
		}

		public static bool CheckTake(LootNodeModel lootNodeModel, ReadOnly.Dictionary<int, IInteractEntityModel> interactEntities, IPositionModel positionModel)
		{
			return false;
		}

		public static bool IsTakeLootNodeDiggingAnimation(ProlongedInteractionModel prolongedInteraction, PlayerRoleDescription role)
		{
			return false;
		}

		public static bool IsTakeLootNodeAnimation(ProlongedInteractionModel prolongedInteraction, PlayerRoleDescription role)
		{
			return false;
		}
	}
}
