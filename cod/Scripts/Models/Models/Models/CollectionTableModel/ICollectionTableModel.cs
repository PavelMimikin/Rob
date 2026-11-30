using System.Collections.Generic;
using Models.Models.CollectionTableDestroy;
using Models.Models.CollectionTableInitialize;
using Models.Models.CollectionTableReward;
using Models.Models.CollectionTableSlot;
using Models.Models.DescriptionModel;
using Models.Models.GatherSettlementCollections;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Collection;

namespace Models.Models.CollectionTableModel
{
	public interface ICollectionTableModel
	{
		DescriptionModel<LocationCollectionTableDescription> DescriptionModel { get; }

		GatherSettlementCollectionsModel GatherSettlementCollectionsModel { get; }

		CollectionTableInitializeModel InitializeModel { get; }

		CollectionTableDestroyModel DestroyModel { get; }

		CollectionTableRewardModel RewardModel { get; }

		IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> SlotModels { get; }

		HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

		IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel<bool>> UpgradeSlots { get; }

		void CreateReward(CollectionDescription collection);

		bool IsRewardEmpty();
	}
}
