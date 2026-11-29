using System;
using System.Collections.Generic;
using Framework.Replication.EnumItem;
using Models.Models.CarUpgradesSettingsOverride;
using Models.Models.CarUpgradesSlots;
using Models.Models.PrimitiveModel;
using Models.References.Car.Upgrades;

namespace Models.Models.CarUpgradesSettings;

public class CarUpgradesSettingsModel
{
	private readonly CarUpgradesDescription _upgradesDescription;

	private readonly CarUpgradesSettingsOverrideModel _overrideModel;

	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> Ecu => null;

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> EngineCooling => null;

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> SteeringRack => null;

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> Suspension => null;

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> Turbocharger => null;

	public CarUpgradesSettingsModel(CarUpgradesDescription upgradesDescription, CarUpgradesSettingsOverrideModel overrideModel)
	{
	}

	public float CalculateUpgradeForForwardMaxVelocity(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	public float CalculateUpgradeForDriveForceAcceleration(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	public float CalculateUpgradeForFWLongFrictionStiffness(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	public float CalculateUpgradeForFWLatFrictionStiffness(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	public float CalculateUpgradeForBWLongFrictionStiffness(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	public float CalculateUpgradeForBWLatFrictionStiffness(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	public float CalculateUpgradeForFWBlockFrictionStiffness(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	public float CalculateUpgradeForBWBlockFrictionStiffness(CarUpgradesSlotsModel upgradesSlots)
	{
		return 0f;
	}

	private float GetUpgradesValue(CarUpgradesSlotsModel upgradesSlots, Func<CarUpgradeEffectDescription, float> upgradeValueFunc)
	{
		return 0f;
	}

	private static float GetUpgradeValue<T>(IPrimitiveModel<T> upgradeModel, IReadOnlyDictionary<T, CarUpgradeEffectDescription> upgradeEffects, Func<CarUpgradeEffectDescription, float> upgradeValueFunc) where T : IEnumItem
	{
		return 0f;
	}
}
