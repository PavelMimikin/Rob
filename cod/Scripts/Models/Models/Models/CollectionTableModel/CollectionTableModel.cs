using System.Collections.Generic;
using System.Runtime.CompilerServices;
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

namespace Models.Models.CollectionTableModel
{
	public class CollectionTableModel : ICollectionTableModel
	{
		[CompilerGenerated]
		private readonly DescriptionModel<LocationCollectionTableDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly GatherSettlementCollectionsModel _003CGatherSettlementCollectionsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollectionTableInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollectionTableDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollectionTableRewardModel _003CRewardModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> _003CSlotModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CInteractIgnoreRigidBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel<bool>> _003CUpgradeSlots_003Ek__BackingField;

		public DescriptionModel<LocationCollectionTableDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public GatherSettlementCollectionsModel GatherSettlementCollectionsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGatherSettlementCollectionsModel_003Ek__BackingField;
			}
		}

		public CollectionTableInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public CollectionTableDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public CollectionTableRewardModel RewardModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardModel_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<CollectionTableSlotDescription, CollectionTableSlotModel> SlotModels
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotModels_003Ek__BackingField;
			}
		}

		public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<CollectionTableUpgradeSlotDescription, IPrimitiveModel<bool>> UpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradeSlots_003Ek__BackingField;
			}
		}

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
}
