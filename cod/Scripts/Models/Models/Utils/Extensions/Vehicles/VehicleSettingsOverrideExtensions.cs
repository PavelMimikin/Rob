using System.Collections.Generic;
using Models.References.Car.Transmission;
using Models.References.Car.Upgrades;
using Models.References.Utils;
using Models.Utils.SerializeReferences;

namespace Models.Utils.Extensions.Vehicles
{
	public static class VehicleSettingsOverrideExtensions
	{
		public static byte[] SerializeCurve(Curve data)
		{
			return null;
		}

		public static Curve DeserializeCurve(byte[] rawData)
		{
			return null;
		}

		public static byte[] SerializeCarTransmissionGears(List<CarTransmissionGearDescription> data)
		{
			return null;
		}

		public static List<CarTransmissionGearDescription> DeserializeCarTransmissionGears(byte[] rawData)
		{
			return null;
		}

		public static byte[] SerializeCarUpgrades<T>(Dictionary<T, CarUpgradeEffectDescription> data, SerializeReferencesExtensions.ItemWriteDelegate<T> writeKeyFunc)
		{
			return null;
		}

		public static Dictionary<T, CarUpgradeEffectDescription> DeserializeCarUpgrades<T>(byte[] rawData, SerializeReferencesExtensions.ItemReadDelegate<T> readKeyFunc)
		{
			return null;
		}
	}
}
