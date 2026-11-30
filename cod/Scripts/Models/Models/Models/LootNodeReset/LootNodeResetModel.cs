using System;
using Models.Models.LootNodeSteps;
using Models.Models.PrimitiveModel;
using Models.References.Container;
using Models.References.LootNode;

namespace Models.Models.LootNodeReset
{
	public class LootNodeResetModel
	{
		private static readonly UnlockStateDescription _lockedState;

		private readonly LootNodeStepsModel _steps;

		private readonly IPrimitiveModel<UnlockStateDescription> _unlockState;

		private readonly IPrimitiveModel<bool> _isEmpty;

		private readonly LocationLootNodeDescription _lootNodeDescription;

		public LootNodeResetModel(LootNodeStepsModel steps, IPrimitiveModel<UnlockStateDescription> unlockState, IPrimitiveModel<bool> isEmpty, LocationLootNodeDescription lootNodeDescription)
		{
		}

		public void Reset(System.Random random)
		{
		}

		private bool GetEmptyState(System.Random random)
		{
			return false;
		}
	}
}
