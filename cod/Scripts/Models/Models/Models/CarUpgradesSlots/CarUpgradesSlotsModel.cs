using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Models.Data.Car;
using Models.Models.CarTrunkInventoryUpgradeSlotsModel;
using Models.Models.PrimitiveModel;
using Models.References.Car.Upgrades;

namespace Models.Models.CarUpgradesSlots
{
	public class CarUpgradesSlotsModel
	{
		[CompilerGenerated]
		private readonly IData _003CData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<AlarmCarUpgradeDescription> _003CAlarm_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<PoliceRadioCarUpgradeDescription> _003CPoliceRadio_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<HornCarUpgradeDescription> _003CHorn_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<EcuCarUpgradeDescription> _003CECU_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<TurbochargerCarUpgradeDescription> _003CTurbocharger_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<EngineCoolingCarUpgradeDescription> _003CEngineCooling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<NitroCarUpgradeDescription> _003CNitro_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<SuspensionCarUpgradeDescription> _003CSuspension_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<SteeringRackCarUpgradeDescription> _003CSteeringRack_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICarTrunkInventoryUpgradeSlotsModel<TrunkInventoryCarUpgradeSlotDescription, TrunkInventoryCarUpgradeDescription> _003CTrunkInventorySlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICarTrunkInventoryUpgradeSlotsModel<TrunkCargoInventoryCarUpgradeSlotDescription, TrunkCargoInventoryCarUpgradeDescription> _003CTrunkCargoInventorySlots_003Ek__BackingField;

		public IData Data
		{
			[CompilerGenerated]
			get
			{
				return _003CData_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<AlarmCarUpgradeDescription> Alarm
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarm_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<PoliceRadioCarUpgradeDescription> PoliceRadio
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceRadio_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<HornCarUpgradeDescription> Horn
		{
			[CompilerGenerated]
			get
			{
				return _003CHorn_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<EcuCarUpgradeDescription> ECU
		{
			[CompilerGenerated]
			get
			{
				return _003CECU_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<TurbochargerCarUpgradeDescription> Turbocharger
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbocharger_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<EngineCoolingCarUpgradeDescription> EngineCooling
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCooling_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<NitroCarUpgradeDescription> Nitro
		{
			[CompilerGenerated]
			get
			{
				return _003CNitro_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<SuspensionCarUpgradeDescription> Suspension
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspension_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<SteeringRackCarUpgradeDescription> SteeringRack
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRack_003Ek__BackingField;
			}
		}

		public ICarTrunkInventoryUpgradeSlotsModel<TrunkInventoryCarUpgradeSlotDescription, TrunkInventoryCarUpgradeDescription> TrunkInventorySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkInventorySlots_003Ek__BackingField;
			}
		}

		public ICarTrunkInventoryUpgradeSlotsModel<TrunkCargoInventoryCarUpgradeSlotDescription, TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventorySlots
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkCargoInventorySlots_003Ek__BackingField;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public CarUpgradesSlotsModel(CarUpgradesSlotsData data)
		{
		}

		public void Clear()
		{
		}

		public void Set(CarUpgradesSlotsModel model)
		{
		}

		public void Swap(CarUpgradesSlotsModel model)
		{
		}

		public CarUpgradeDescription GetDescriptionByType(CarUpgradeType upgradeType, int slotIndex)
		{
			return null;
		}

		private void Set(AlarmCarUpgradeDescription alarm, PoliceRadioCarUpgradeDescription policeRadio, HornCarUpgradeDescription horn, EcuCarUpgradeDescription ecu, TurbochargerCarUpgradeDescription turbocharger, EngineCoolingCarUpgradeDescription engineCooling, NitroCarUpgradeDescription nitro, SuspensionCarUpgradeDescription suspension, SteeringRackCarUpgradeDescription steeringRack)
		{
		}
	}
}
