using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Cargo;
using Models.References.Collection;

namespace Models.Data.Settlement
{
	public class CollectionTableData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> _003CSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<CargoDescription> _003CReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CollectionTableUpgradeSlotDescription, IPrimitiveData<bool>> _003CUpgradeSlots_003Ek__BackingField;

		public ReferenceMapData<CollectionTableSlotDescription, CollectionTableSlotData> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public IPrimitiveData<CargoDescription> Reward
		{
			[CompilerGenerated]
			get
			{
				return _003CReward_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CollectionTableUpgradeSlotDescription, IPrimitiveData<bool>> UpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CUpgradeSlots_003Ek__BackingField;
			}
		}
	}
}
