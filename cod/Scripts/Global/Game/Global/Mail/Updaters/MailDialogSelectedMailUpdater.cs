using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Mail.Models;
using Game.Global.Mail.Views;
using Game.Global.SkinCenter;
using Game.Global.UI;
using Models.Models.Coins;
using Models.Models.Mail;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Mail.Updaters
{
	public class MailDialogSelectedMailUpdater : IUpdater
	{
		private readonly MailboxModel _mailboxModel;

		private readonly MailDialogModel _dialogModel;

		private readonly MailDialogView _view;

		private readonly MailViewDescriptions _mailViewDescriptions;

		private readonly IMailClaimAttachmentsStrategy _claimAttachmentsStrategy;

		private readonly MailAttachmentOwnedSkins _ownedSkins;

		private readonly CoinsAccessModel _coinsAccessModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly PointerButtonsItemModel _tooltipItemsModel;

		private readonly IComponentInstantiateContent<MailDialogErrorLabelView> _errorLabelContent;

		private readonly List<IDisposableContent<MailDialogErrorLabelView>> _currencyErrors;

		private readonly List<IDisposableContent<MailDialogErrorLabelView>> _itemsErrors;

		private readonly List<MailItemContext> _allContexts;

		private int _shownMailId;

		private long _wasMailboxChangeTs;

		private bool _wasCanClaimAttachmentsHere;

		private bool _wasCanClaimAttachmentsNow;

		private bool _wasCanClaimSomethingNow;

		private bool _wasHasBankAccount;

		private ulong _wasClaimedMask;

		public MailDialogSelectedMailUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, MailDialogView view, GlobalScreenContent globalScreenContent, MailAttachmentOwnedSkins ownedSkins, SkinCenterModel skinCenterModel, CoinsAccessModel coinsAccessModel, IMailClaimAttachmentsStrategy claimAttachmentsStrategy, IComponentInstantiateContent<MailDialogErrorLabelView> errorLabelContent, PointerButtonsItemModel tooltipItemsModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void Rebuild()
		{
		}

		private void RebuildCurrencyTooltips(MailModel mail)
		{
		}

		private void RefreshDynamic()
		{
		}

		private static void RefreshCurrency(MailDialogCurrencyView currencyView, int amount, int claimedAmount)
		{
		}

		private void RefreshErrors(bool canClaimCash, bool canClaimItems, bool canClaimAttachmentsHere, bool allFit, bool coinsBlockedByBankAccount)
		{
		}

		private void FillCurrencyErrors(bool canClaimCash, bool canClaimAttachmentsHere, bool allFit, bool coinsBlockedByBankAccount)
		{
		}

		private void FillItemsErrors(bool canClaimAttachmentsHere, bool allFit)
		{
		}

		private void AddError(List<IDisposableContent<MailDialogErrorLabelView>> errors, Transform container, LocalizedString message)
		{
		}

		private void ClearErrors(List<IDisposableContent<MailDialogErrorLabelView>> errors)
		{
		}

		private void ClearErrors()
		{
		}
	}
}
