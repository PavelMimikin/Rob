using System.Collections.Generic;
using Models.Data.Settlement;
using Models.Models.CollectionTableDestroy;
using Models.Models.CollectionTableInitialize;
using Models.Models.CollectionTableReward;
using Models.Models.CollectionTableSlot;
using Models.Models.DescriptionModel;
using Models.Models.GatherSettlementCollections;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Collection;

namespace Models.Models.CollectionTableModel;

public class CollectionTableModel : ICollectionTableModel
{
	public DescriptionModel<LocationCollectionTableDescription> DescriptionModel { get; }

	public GatherSettlementCollectionsModel GatherSettlementCollectionsModel { get; }

	public CollectionTableInitializeModel InitializeModel { get; }

	public CollectionTableDestroyModel DestroyModel { get; }

	public CollectionTableRewardModel RewardModel { get; }

	public IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> SlotModels { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel<bool>> UpgradeSlots { get; }

	public CollectionTableModel(CollectionTableData data)
	{
	}

	public void CreateReward(CollectionDescription collection)
	{
	}

	public bool IsRewardEmpty()
	{
		return false;
	}
}
