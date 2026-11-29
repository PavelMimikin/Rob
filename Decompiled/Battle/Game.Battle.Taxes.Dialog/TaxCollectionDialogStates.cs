using System;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Taxes.Dialog;

[Serializable]
public class TaxCollectionDialogStates
{
	public enum TaxAvailability
	{
		NoTaxes,
		HasTaxes
	}

	public enum NotificationState
	{
		NoNotification,
		HasNotification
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
