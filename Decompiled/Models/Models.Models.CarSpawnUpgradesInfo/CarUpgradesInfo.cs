using Models.References.Car.Upgrades;

namespace Models.Models.CarSpawnUpgradesInfo;

public class CarUpgradesInfo
{
	public AlarmCarUpgradeDescription Alarm { get; }

	public PoliceRadioCarUpgradeDescription PoliceRadio { get; }

	public HornCarUpgradeDescription Horn { get; }

	public EcuCarUpgradeDescription ECU { get; }

	public TurbochargerCarUpgradeDescription Turbocharger { get; }

	public EngineCoolingCarUpgradeDescription EngineCooling { get; }

	public NitroCarUpgradeDescription Nitro { get; }

	public SuspensionCarUpgradeDescription Suspension { get; }

	public SteeringRackCarUpgradeDescription SteeringRack { get; }

	public CarUpgradesInfo(AlarmCarUpgradeDescription alarm, PoliceRadioCarUpgradeDescription policeRadio, HornCarUpgradeDescription horn, EcuCarUpgradeDescription ecu, TurbochargerCarUpgradeDescription turbocharger, EngineCoolingCarUpgradeDescription engineCooling, NitroCarUpgradeDescription nitro, SuspensionCarUpgradeDescription suspension, SteeringRackCarUpgradeDescription steeringRack)
	{
	}
}
