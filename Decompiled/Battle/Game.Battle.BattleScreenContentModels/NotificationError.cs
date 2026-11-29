using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentModels;

[Serializable]
public class NotificationError
{
	public enum Type
	{
		None,
		NotFound,
		SameSpace,
		NotEnoughSpace,
		UnableToPerformAction,
		NotEnoughMoney,
		UnablePutToVehicleLoot,
		SellEquipWithContent,
		AlreadyContainsSameTypeModule,
		ImpossibleExchange,
		HasNotBankAccount
	}

	[field: SerializeField]
	public LocalizedString NotEnoughSpace { get; private set; }

	[field: SerializeField]
	public LocalizedString UnableToPerformAction { get; private set; }

	[field: SerializeField]
	public LocalizedString NotEnoughMoney { get; private set; }

	[field: SerializeField]
	public LocalizedString NotEnoughCoins { get; private set; }

	[field: SerializeField]
	public LocalizedString UnablePutToVehicleLoot { get; private set; }

	[field: SerializeField]
	public LocalizedString SellEquipWithContent { get; private set; }

	[field: SerializeField]
	public LocalizedString NotFoundChargableItem { get; private set; }

	[field: SerializeField]
	public LocalizedString AlreadyContainsSameTypeModule { get; private set; }

	[field: SerializeField]
	public LocalizedString ImpossibleExchange { get; private set; }

	[field: SerializeField]
	public LocalizedString ConsumableItemEmpty { get; private set; }

	[field: SerializeField]
	public LocalizedString NeedOpenBankAccount { get; private set; }

	public string GetErrorText(Type errorType)
	{
		return null;
	}
}
