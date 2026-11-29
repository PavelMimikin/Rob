using System;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoProductionWorkbench;
using Models.References.Inventory;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class CargoDescription : MyEnumItem
{
	public RarityItem Rare { get; }

	public long TakeTime { get; }

	public int ArrestCoinsReward { get; }

	public int ExchangeCoinsReward { get; }

	public Func<CargoWorkbenchTypeDescription> OpenWorkbenchTypeFunc { get; }

	public CargoWorkbenchTypeDescription OpenWorkbenchType => null;

	public long OpenTime { get; }

	public CargoCarryType CarryType { get; }

	public bool BreakBreakableCollidersOnFalling { get; }

	public int ExchangeCumulativePoints { get; }

	public long ExchangeTime { get; }

	public Func<CargoDescription> ExchangeCargoFunc { get; }

	public CargoDescription ExchangeCargo => null;

	public Func<CargoDescription> ImprovedExchangeCargoFunc { get; }

	public CargoDescription ImprovedExchangeCargo => null;

	public bool CanBeExchanged => false;

	public Func<CumulativeCargoDescription> CumulativeCargoFunc { get; }

	public CumulativeCargoDescription CumulativeCargo => null;

	public bool IsCumulative => false;

	public Func<CargoProductionWorkbenchRecipeDescription> CargoProductionWorkbenchRecipeFunc { get; }

	public CargoProductionWorkbenchRecipeDescription CargoProductionWorkbenchRecipe => null;

	public bool ContainsRecipeForCargoProductionWorkbench => false;

	public Func<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeFunc { get; }

	public CargoChargeWorkbenchTypeDescription CargoChargeWorkbenchType => null;

	public bool CanPutInChargeWorkbench => false;

	public Func<ChargedCargoCollectRewardDescription> ChargedCargoCollectRewardFunc { get; }

	public ChargedCargoCollectRewardDescription ChargedCargoCollectReward => null;

	public bool HasChargedCargoCollectReward => false;

	public CargoDescription(string id, int index, RarityItem rare, long takeTime, int arrestCoinsReward, int exchangeCoinsReward, Func<CargoWorkbenchTypeDescription> openWorkbenchTypeFunc, long openTime, CargoCarryType carryType, bool breakBreakableCollidersOnFalling, int exchangeCumulativePoints, long exchangeTime, Func<CargoDescription> exchangeCargoFunc, Func<CargoDescription> improvedExchangeCargoFunc, Func<CumulativeCargoDescription> cumulativeCargoFunc, Func<CargoProductionWorkbenchRecipeDescription> cargoProductionWorkbenchRecipeFunc, Func<CargoChargeWorkbenchTypeDescription> cargoChargeWorkbenchTypeFunc, Func<ChargedCargoCollectRewardDescription> chargedCargoCollectRewardFunc)
		: base(null, 0)
	{
	}
}
