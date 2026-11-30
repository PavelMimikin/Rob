using System.Collections.Generic;
using Models.Data.SettingsOverride.Cars;
using Models.References.Car.Upgrades;

namespace Models.Models.CarUpgradesSettingsOverride
{
	public class CarUpgradesSettingsOverrideModel
	{
		private readonly CarUpgradesSettingsOverrideData _data;

		private int _dataVersion;

		private Dictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> _ecu;

		private Dictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> _engineCooling;

		private Dictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> _steeringRack;

		private Dictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> _suspension;

		private Dictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> _turbocharger;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

		public IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription> Ecu
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription> EngineCooling
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription> SteeringRack
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription> Suspension
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription> Turbocharger
		{
			get
			{
				return null;
			}
		}

		public CarUpgradesSettingsOverrideModel(CarUpgradesSettingsOverrideData data)
		{
		}

		public void SetOverrideData(byte[] ecu, byte[] engineCooling, byte[] steeringRack, byte[] suspension, byte[] turbocharger)
		{
		}

		private void AlignLocalVersionWithDataVersion()
		{
		}
	}
}
