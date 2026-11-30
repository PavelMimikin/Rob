using System.Collections.Generic;
using Content.ContentWrappers;
using Core.Updater;
using Game.Common;
using Game.Global.ModalDialog;
using Game.Global.ProcessingDialog;
using Game.Shared.Models;

namespace Game.Global.Payments.DeliveredDialog
{
	public class PurchaseDeliveredNotificationUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly PaymentsModel _paymentsModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly ProcessingScreenModel _processingScreenModel;

		private readonly LoadingModel _loadingModel;

		private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenContent;

		private readonly HashSet<string> _viewedOrderIds;

		private PurchaseModel _shownPurchase;

		private bool _isShownPurchaseViewed;

		public PurchaseDeliveredNotificationUpdater(GlobalModel globalModel, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenContent)
		{
		}

		public void Update()
		{
		}

		private void ShowDialog(PurchaseModel purchase)
		{
		}

		private void UpdateShownDialog()
		{
		}

		private void CloseViewedDialog()
		{
		}

		private void OnDialogClosed()
		{
		}

		private void ConfirmDeliveriesWithoutDialog()
		{
		}

		private void ConfirmDelivery(string orderId)
		{
		}

		private PurchaseModel FindPurchaseToShow()
		{
			return null;
		}

		private bool CanShowOnCurrentScreen()
		{
			return false;
		}
	}
}
