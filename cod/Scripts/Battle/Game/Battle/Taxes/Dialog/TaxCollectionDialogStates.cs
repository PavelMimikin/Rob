using System;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Taxes.Dialog
{
	[Serializable]
	public class TaxCollectionDialogStates
	{
		public enum TaxAvailability
		{
			NoTaxes = 0,
			HasTaxes = 1
		}

		public enum NotificationState
		{
			NoNotification = 0,
			HasNotification = 1
		}

		[field: SerializeField]
		public StateGroup TabsStateGroup { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(TaxAvailability))]
		public EnumStateElement<TaxAvailability> TaxesState { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(NotificationState))]
		public EnumStateElement<NotificationState> SettlementNotificationState { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(NotificationState))]
		public EnumStateElement<NotificationState> ClanNotificationState { get; private set; }
	}
}
