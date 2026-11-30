using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.CargoExchangeWorkbench;

namespace Models.Data.Settlement.CargoExchangeWorkbench
{
	public class CargoExchangeWorkbenchData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CargoExchangeWorkbenchDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotData> _003CSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoExchangeWorkbenchSpeedupUpgradeDescription>> _003CSpeedupUpgradeSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> _003CAdditionalSlotUpgradeSlots_003Ek__BackingField;

		public IPrimitiveData<CargoExchangeWorkbenchDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotData> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveData<CargoExchangeWorkbenchSpeedupUpgradeDescription>> SpeedupUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedupUpgradeSlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveData<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradeSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CAdditionalSlotUpgradeSlots_003Ek__BackingField;
			}
		}

		public CargoExchangeWorkbenchData()
		{
		}

		public CargoExchangeWorkbenchData(CargoExchangeWorkbenchData data)
		{
		}
	}
}
