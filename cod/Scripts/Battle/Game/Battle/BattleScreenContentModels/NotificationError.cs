using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentModels
{
	[Serializable]
	public class NotificationError
	{
		public enum Type
		{
			None = 0,
			NotFound = 1,
			SameSpace = 2,
			NotEnoughSpace = 3,
			UnableToPerformAction = 4,
			NotEnoughMoney = 5,
			UnablePutToVehicleLoot = 6,
			SellEquipWithContent = 7,
			AlreadyContainsSameTypeModule = 8,
			ImpossibleExchange = 9,
			HasNotBankAccount = 10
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
}
