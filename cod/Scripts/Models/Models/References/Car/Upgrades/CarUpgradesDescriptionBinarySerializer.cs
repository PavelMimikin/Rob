using System;
using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Enum;

namespace Models.References.Car.Upgrades
{
	public static class CarUpgradesDescriptionBinarySerializer
	{
		public static void WriteCarUpgradesDescription(this IBinaryWriteStream stream0, CarUpgradesDescription value)
		{
		}

		public static bool TryReadCarUpgradesDescription(this IBinaryReadStream stream0, ReadOnlyEnum<EcuCarUpgradeDescription> EcuCarUpgradeDescriptionEnum, ReadOnlyEnum<EngineCoolingCarUpgradeDescription> EngineCoolingCarUpgradeDescriptionEnum, ReadOnlyEnum<SteeringRackCarUpgradeDescription> SteeringRackCarUpgradeDescriptionEnum, ReadOnlyEnum<SuspensionCarUpgradeDescription> SuspensionCarUpgradeDescriptionEnum, ReadOnlyEnum<TurbochargerCarUpgradeDescription> TurbochargerCarUpgradeDescriptionEnum, out CarUpgradesDescription value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<EcuCarUpgradeDescription> EcuCarUpgradeDescriptionEnum, out Lazy<IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<EngineCoolingCarUpgradeDescription> EngineCoolingCarUpgradeDescriptionEnum, out Lazy<IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<SteeringRackCarUpgradeDescription> SteeringRackCarUpgradeDescriptionEnum, out Lazy<IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<SuspensionCarUpgradeDescription> SuspensionCarUpgradeDescriptionEnum, out Lazy<IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> value0)
		{
			value0 = null;
			return false;
		}

		private static bool TryReadLazy(this IBinaryReadStream stream0, ReadOnlyEnum<TurbochargerCarUpgradeDescription> TurbochargerCarUpgradeDescriptionEnum, out Lazy<IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> value0)
		{
			value0 = null;
			return false;
		}
	}
}
