using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Core;
using Core.Updater;
using Game.Global.Offers;
using Game.Global.Payments;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI.SkinCenter;
using Game.UI;
using Models.References;
using Models.References.Transaction;
using UnityEngine;

namespace Game.Global.SkinCenter.UI.ViewUpdaters
{
	public class SkinCenterCoinsViewUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterContainerView _coinsContainerView;

		private readonly PaymentsModel _paymentsModel;

		[TupleElementNames(new string[] { "Pack", "Transaction", "View" })]
		private readonly List<ValueTuple<CryptoCoinsPackDescription, TransactionDescription, SkinCenterCoinsPackView>> _purchasablePacks;

		private bool _isActive;

		private int _storeInfoVersion;

		public SkinCenterCoinsViewUpdater(SkinCenterDialogModel dialogModel, ClickableItemsModel<CryptoCoinsPackDescription> clickableCoinsPacksModel, SkinCenterContainerView coinsContainerView, RectTransform packContainer, IComponentInstantiateContent<SkinCenterCoinsPackView> coinsPackContent, CryptoCoinsPackViewDescriptions cryptoCoinsPackViewDescriptions, PaymentsModel paymentsModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void ApplyStoreInfo()
		{
		}
	}
}
