using System;
using System.Runtime.CompilerServices;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class CargoDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly RarityItem _003CRare_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTakeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CArrestCoinsReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CExchangeCoinsReward_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoWorkbenchTypeDescription> _003COpenWorkbenchTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003COpenTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoCarryType _003CCarryType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CBreakBreakableCollidersOnFalling_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CExchangeCumulativePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CExchangeTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CExchangeCargoFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CImprovedExchangeCargoFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CumulativeCargoDescription> _003CCumulativeCargoFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoProductionWorkbenchRecipeDescription> _003CCargoProductionWorkbenchRecipeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoChargeWorkbenchTypeDescription> _003CCargoChargeWorkbenchTypeFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<ChargedCargoCollectRewardDescription> _003CChargedCargoCollectRewardFunc_003Ek__BackingField;

		public RarityItem Rare
		{
			[CompilerGenerated]
			get
			{
				return _003CRare_003Ek__BackingField;
			}
		}

		public long TakeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTakeTime_003Ek__BackingField;
			}
		}

		public int ArrestCoinsReward
		{
			[CompilerGenerated]
			get
			{
				return _003CArrestCoinsReward_003Ek__BackingField;
			}
		}

		public int ExchangeCoinsReward
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeCoinsReward_003Ek__BackingField;
			}
		}

		public Func<CargoWorkbenchTypeDescription> OpenWorkbenchTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003COpenWorkbenchTypeFunc_003Ek__BackingField;
			}
		}

		public CargoWorkbenchTypeDescription OpenWorkbenchType
		{
			get
			{
				return null;
			}
		}

		public long OpenTime
		{
			[CompilerGenerated]
			get
			{
				return _003COpenTime_003Ek__BackingField;
			}
		}

		public CargoCarryType CarryType
		{
			[CompilerGenerated]
			get
			{
				return _003CCarryType_003Ek__BackingField;
			}
		}

		public bool BreakBreakableCollidersOnFalling
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakBreakableCollidersOnFalling_003Ek__BackingField;
			}
		}

		public int ExchangeCumulativePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeCumulativePoints_003Ek__BackingField;
			}
		}

		public long ExchangeTime
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeTime_003Ek__BackingField;
			}
		}

		public Func<CargoDescription> ExchangeCargoFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CExchangeCargoFunc_003Ek__BackingField;
			}
		}

		public CargoDescription ExchangeCargo
		{
			get
			{
				return null;
			}
		}

		public Func<CargoDescription> ImprovedExchangeCargoFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CImprovedExchangeCargoFunc_003Ek__BackingField;
			}
		}

		public CargoDescription ImprovedExchangeCargo
		{
			get
			{
				return null;
			}
		}

		public bool CanBeExchanged
		{
			get
			{
				return false;
			}
		}

		public Func<CumulativeCargoDescription> CumulativeCargoFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeCargoFunc_003Ek__BackingField;
			}
		}

		public CumulativeCargoDescription CumulativeCargo
		{
			get
			{
				return null;
			}
		}

		public bool IsCumulative
		{
			get
			{
				return false;
			}
		}

		public Func<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchRecipeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchRecipeFunc_003Ek__BackingField;
			}
		}

		public CargoProductionWorkbenchRecipeDescription CargoProductionWorkbenchRecipe
		{
			get
			{
				return null;
			}
		}

		public bool ContainsRecipeForCargoProductionWorkbench
		{
			get
			{
				return false;
			}
		}

		public Func<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchTypeFunc_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchTypeDescription CargoChargeWorkbenchType
		{
			get
			{
				return null;
			}
		}

		public bool CanPutInChargeWorkbench
		{
			get
			{
				return false;
			}
		}

		public Func<ChargedCargoCollectRewardDescription> ChargedCargoCollectRewardFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CChargedCargoCollectRewardFunc_003Ek__BackingField;
			}
		}

		public ChargedCargoCollectRewardDescription ChargedCargoCollectReward
		{
			get
			{
				return null;
			}
		}

		public bool HasChargedCargoCollectReward
		{
			get
			{
				return false;
			}
		}

		public CargoDescription(string id, int index, RarityItem rare, long takeTime, int arrestCoinsReward, int exchangeCoinsReward, Func<CargoWorkbenchTypeDescription> openWorkbenchTypeFunc, long openTime, CargoCarryType carryType, bool breakBreakableCollidersOnFalling, int exchangeCumulativePoints, long exchangeTime, Func<CargoDescription> exchangeCargoFunc, Func<CargoDescription> improvedExchangeCargoFunc, Func<CumulativeCargoDescription> cumulativeCargoFunc, Func<CargoProductionWorkbenchRecipeDescription> cargoProductionWorkbenchRecipeFunc, Func<CargoChargeWorkbenchTypeDescription> cargoChargeWorkbenchTypeFunc, Func<ChargedCargoCollectRewardDescription> chargedCargoCollectRewardFunc)
			: base(null, 0)
		{
		}
	}
}
