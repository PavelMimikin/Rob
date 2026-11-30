using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car.Upgrades
{
	[BinarySerializable]
	public class CarUpgradesDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> _003CEcuCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> _003CEngineCoolingCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> _003CSteeringRackCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> _003CSuspensionCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> _003CTurbochargerCollection_003Ek__BackingField;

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

		public Lazy<IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> EcuCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CEcuCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> EngineCoolingCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CEngineCoolingCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> SteeringRackCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CSteeringRackCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> SuspensionCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> TurbochargerCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CTurbochargerCollection_003Ek__BackingField;
			}
		}

		public CarUpgradesDescription(string id, int index, Lazy<IReadOnlyDictionary<EcuCarUpgradeDescription, CarUpgradeEffectDescription>> ecuCollection, Lazy<IReadOnlyDictionary<EngineCoolingCarUpgradeDescription, CarUpgradeEffectDescription>> engineCoolingCollection, Lazy<IReadOnlyDictionary<SteeringRackCarUpgradeDescription, CarUpgradeEffectDescription>> steeringRackCollection, Lazy<IReadOnlyDictionary<SuspensionCarUpgradeDescription, CarUpgradeEffectDescription>> suspensionCollection, Lazy<IReadOnlyDictionary<TurbochargerCarUpgradeDescription, CarUpgradeEffectDescription>> turbochargerCollection)
			: base(null, 0)
		{
		}
	}
}
