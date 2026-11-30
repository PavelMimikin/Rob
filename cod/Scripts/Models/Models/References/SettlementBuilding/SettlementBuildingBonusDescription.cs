using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Cargo;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Location;
using References.Attributes;

namespace Models.References.SettlementBuilding
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class SettlementBuildingBonusDescription
	{
		[CompilerGenerated]
		private readonly float _003CWeaponDiscount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CEquipmentDiscount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CChargedCargoCollectBonusRewardProbability_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly SettlementBuildingDefensePointsBonusDescription _003CDefensePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<LocationDescription> _003CLocationFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<HashSet<CargoDescription>> _003CImprovedCargoesToExchangeLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchTypeDescription> _003CCargoChargeCollectRewardBonusWorkbenchTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<Dictionary<CargoProductionWorkbenchDescription, float>> _003CCargoProductionWorkbenchesSpeedModifierLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<Dictionary<CargoChargeWorkbenchTypeDescription, float>> _003CCargoChargeWorkbenchesSpeedModifiersLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<Dictionary<CargoWorkbenchTypeDescription, float>> _003CCargoOpenWorkbenchesSpeedModifiersLazy_003Ek__BackingField;

		public float WeaponDiscount
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponDiscount_003Ek__BackingField;
			}
		}

		public bool HasWeaponDiscount
		{
			get
			{
				return false;
			}
		}

		public float EquipmentDiscount
		{
			[CompilerGenerated]
			get
			{
				return _003CEquipmentDiscount_003Ek__BackingField;
			}
		}

		public bool HasEquipmentDiscount
		{
			get
			{
				return false;
			}
		}

		public float ChargedCargoCollectBonusRewardProbability
		{
			[CompilerGenerated]
			get
			{
				return _003CChargedCargoCollectBonusRewardProbability_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public SettlementBuildingDefensePointsBonusDescription DefensePoints
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CDefensePoints_003Ek__BackingField;
			}
		}

		public bool HasDefensePoints
		{
			get
			{
				return false;
			}
		}

		public Func<LocationDescription> LocationFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLocationFunc_003Ek__BackingField;
			}
		}

		public LocationDescription LocationDescription
		{
			get
			{
				return null;
			}
		}

		public bool HasSpecificLocation
		{
			get
			{
				return false;
			}
		}

		public Lazy<HashSet<CargoDescription>> ImprovedCargoesToExchangeLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CImprovedCargoesToExchangeLazy_003Ek__BackingField;
			}
		}

		public HashSet<CargoDescription> ImprovedCargoesToExchange
		{
			get
			{
				return null;
			}
		}

		public bool HasImprovedCargoesToExchange
		{
			get
			{
				return false;
			}
		}

		public Func<CargoChargeWorkbenchTypeDescription> CargoChargeCollectRewardBonusWorkbenchTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeCollectRewardBonusWorkbenchTypeFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchTypeDescription CargoChargeCollectRewardBonusWorkbenchType
		{
			get
			{
				return null;
			}
		}

		public bool HasCargoChargeCollectRewardBonus
		{
			get
			{
				return false;
			}
		}

		public Lazy<Dictionary<CargoProductionWorkbenchDescription, float>> CargoProductionWorkbenchesSpeedModifierLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchesSpeedModifierLazy_003Ek__BackingField;
			}
		}

		public Dictionary<CargoProductionWorkbenchDescription, float> CargoProductionWorkbenchesSpeedModifier
		{
			get
			{
				return null;
			}
		}

		public bool HasCargoProductionWorkbenchesSpeedModifier
		{
			get
			{
				return false;
			}
		}

		public Lazy<Dictionary<CargoChargeWorkbenchTypeDescription, float>> CargoChargeWorkbenchesSpeedModifiersLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchesSpeedModifiersLazy_003Ek__BackingField;
			}
		}

		public Dictionary<CargoChargeWorkbenchTypeDescription, float> CargoChargeWorkbenchesSpeedModifiers
		{
			get
			{
				return null;
			}
		}

		public bool HasCargoChargeWorkbenchesSpeedModifiers
		{
			get
			{
				return false;
			}
		}

		public Lazy<Dictionary<CargoWorkbenchTypeDescription, float>> CargoOpenWorkbenchesSpeedModifiersLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchesSpeedModifiersLazy_003Ek__BackingField;
			}
		}

		public Dictionary<CargoWorkbenchTypeDescription, float> CargoOpenWorkbenchesSpeedModifiers
		{
			get
			{
				return null;
			}
		}

		public bool HasCargoOpenWorkbenchesSpeedModifiers
		{
			get
			{
				return false;
			}
		}

		public SettlementBuildingBonusDescription(float weaponDiscount, float equipmentDiscount, float chargedCargoCollectBonusRewardProbability, [System.Runtime.CompilerServices.Nullable(2)] SettlementBuildingDefensePointsBonusDescription defensePoints, Func<LocationDescription> locationFunc, Lazy<HashSet<CargoDescription>> improvedCargoesToExchangeLazy, Func<CargoChargeWorkbenchTypeDescription> cargoChargeCollectRewardBonusWorkbenchTypeFunc, Lazy<Dictionary<CargoProductionWorkbenchDescription, float>> cargoProductionWorkbenchesSpeedModifierLazy, Lazy<Dictionary<CargoChargeWorkbenchTypeDescription, float>> cargoChargeWorkbenchesSpeedModifiersLazy, Lazy<Dictionary<CargoWorkbenchTypeDescription, float>> cargoOpenWorkbenchesSpeedModifiersLazy)
		{
		}

		private static SettlementBuildingBonusDescription New(float weaponDiscount, float equipmentDiscount, float chargedCargoCollectBonusRewardProbability, [System.Runtime.CompilerServices.Nullable(2)] SettlementBuildingDefensePointsBonusDescription defensePoints, Func<LocationDescription> locationFunc, HashSet<CargoDescription> improvedCargoesToExchange, CargoChargeWorkbenchTypeDescription cargoChargeCollectRewardBonusWorkbenchType, Dictionary<CargoProductionWorkbenchDescription, float> cargoProductionWorkbenchesSpeedModifier, Dictionary<CargoChargeWorkbenchTypeDescription, float> cargoChargeWorkbenchesSpeedModifiers, Dictionary<CargoWorkbenchTypeDescription, float> cargoOpenWorkbenchesSpeedModifiers)
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateEmptyBonus()
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateWeaponDiscount(float weaponDiscount)
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateEquipmentDiscount(float equipmentDiscount)
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateDefensePoints(int mainBuildingPoints, int outbuildingPoints, int compoundWallPoints, int settlementLocationEntityPoints)
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateSpecificLocation(Func<LocationDescription> locationFunc)
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateImprovedCargoExchange(HashSet<CargoDescription> improvedCargoesToExchange)
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateChargedCargoesWithCollectRewardBonuses(CargoChargeWorkbenchTypeDescription cargoChargeCollectRewardBonusWorkbenchType, float chargedCargoCollectBonusRewardProbability)
		{
			return null;
		}

		public static SettlementBuildingBonusDescription CreateWorkbenchesSpeedModifierBonuses(Dictionary<CargoProductionWorkbenchDescription, float> cargoProductionWorkbenchesSpeedModifier, Dictionary<CargoChargeWorkbenchTypeDescription, float> cargoChargeWorkbenchesSpeedModifier, Dictionary<CargoWorkbenchTypeDescription, float> cargoOpenWorkbenchesSpeedModifier)
		{
			return null;
		}
	}
}
