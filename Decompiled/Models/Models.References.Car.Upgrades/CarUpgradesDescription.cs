using System;
using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car.Upgrades;

[BinarySerializable]
public class CarUpgradesDescription : MyEnumItem
{
	public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> Ecu => null;

	public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> EngineCooling => null;

	public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> SteeringRack => null;

	public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> Suspension => null;

	public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> Turbocharger => null;

	public Lazy<IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> EcuCollection { get; }

	public Lazy<IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> EngineCoolingCollection { get; }

	public Lazy<IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> SteeringRackCollection { get; }

	public Lazy<IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> SuspensionCollection { get; }

	public Lazy<IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> TurbochargerCollection { get; }

	public CarUpgradesDescription(string id, int index, Lazy<IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> ecuCollection, Lazy<IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> engineCoolingCollection, Lazy<IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> steeringRackCollection, Lazy<IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> suspensionCollection, Lazy<IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> turbochargerCollection)
		: base(null, 0)
	{
	}
}
