using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References.Car.Upgrades;

namespace Models.Data.Car
{
	public class CarUpgradesSlotsData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<AlarmCarUpgradeDescription> _003CAlarm_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<PoliceRadioCarUpgradeDescription> _003CPoliceRadio_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<HornCarUpgradeDescription> _003CHorn_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<EcuCarUpgradeDescription> _003CECU_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<TurbochargerCarUpgradeDescription> _003CTurbocharger_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<EngineCoolingCarUpgradeDescription> _003CEngineCooling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<NitroCarUpgradeDescription> _003CNitro_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SuspensionCarUpgradeDescription> _003CSuspension_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<SteeringRackCarUpgradeDescription> _003CSteeringRack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<TrunkInventoryCarUpgradeSlotDescription, IPrimitiveData<TrunkInventoryCarUpgradeDescription>> _003CTrunkInventorySlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<TrunkCargoInventoryCarUpgradeSlotDescription, IPrimitiveData<TrunkCargoInventoryCarUpgradeDescription>> _003CTrunkCargoInventorySlots_003Ek__BackingField;

		public IPrimitiveData<AlarmCarUpgradeDescription> Alarm
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarm_003Ek__BackingField;
			}
		}

		public IPrimitiveData<PoliceRadioCarUpgradeDescription> PoliceRadio
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceRadio_003Ek__BackingField;
			}
		}

		public IPrimitiveData<HornCarUpgradeDescription> Horn
		{
			[CompilerGenerated]
			get
			{
				return _003CHorn_003Ek__BackingField;
			}
		}

		public IPrimitiveData<EcuCarUpgradeDescription> ECU
		{
			[CompilerGenerated]
			get
			{
				return _003CECU_003Ek__BackingField;
			}
		}

		public IPrimitiveData<TurbochargerCarUpgradeDescription> Turbocharger
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbocharger_003Ek__BackingField;
			}
		}

		public IPrimitiveData<EngineCoolingCarUpgradeDescription> EngineCooling
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCooling_003Ek__BackingField;
			}
		}

		public IPrimitiveData<NitroCarUpgradeDescription> Nitro
		{
			[CompilerGenerated]
			get
			{
				return _003CNitro_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SuspensionCarUpgradeDescription> Suspension
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension_003Ek__BackingField;
			}
		}

		public IPrimitiveData<SteeringRackCarUpgradeDescription> SteeringRack
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRack_003Ek__BackingField;
			}
		}

		public ReferenceMapData<TrunkInventoryCarUpgradeSlotDescription, IPrimitiveData<TrunkInventoryCarUpgradeDescription>> TrunkInventorySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkInventorySlots_003Ek__BackingField;
			}
		}

		public ReferenceMapData<TrunkCargoInventoryCarUpgradeSlotDescription, IPrimitiveData<TrunkCargoInventoryCarUpgradeDescription>> TrunkCargoInventorySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkCargoInventorySlots_003Ek__BackingField;
			}
		}
	}
}
