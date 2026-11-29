using Framework.Replication.Data;
using Models.Data.Car;
using Models.Models.CarTrunkInventoryUpgradeSlotsModel;
using Models.Models.PrimitiveModel;
using Models.References.Car.Upgrades;

namespace Models.Models.CarUpgradesSlots;

public class CarUpgradesSlotsModel
{
	public IData Data { get; }

	public IPrimitiveModel<AlarmCarUpgradeDescription> Alarm { get; }

	public IPrimitiveModel<PoliceRadioCarUpgradeDescription> PoliceRadio { get; }

	public IPrimitiveModel<HornCarUpgradeDescription> Horn { get; }

	public IPrimitiveModel<EcuCarUpgradeDescription> ECU { get; }

	public IPrimitiveModel<TurbochargerCarUpgradeDescription> Turbocharger { get; }

	public IPrimitiveModel<EngineCoolingCarUpgradeDescription> EngineCooling { get; }

	public IPrimitiveModel<NitroCarUpgradeDescription> Nitro { get; }

	public IPrimitiveModel<SuspensionCarUpgradeDescription> Suspension { get; }

	public IPrimitiveModel<SteeringRackCarUpgradeDescription> SteeringRack { get; }

	public ICarTrunkInventoryUpgradeSlotsModel<TrunkInventoryCarUpgradeSlotDescription, TrunkInventoryCarUpgradeDescription> TrunkInventorySlots { get; }

	public ICarTrunkInventoryUpgradeSlotsModel<TrunkCargoInventoryCarUpgradeSlotDescription, TrunkCargoInventoryCarUpgradeDescription> TrunkCargoInventorySlots { get; }

	public bool IsEmpty => false;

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
