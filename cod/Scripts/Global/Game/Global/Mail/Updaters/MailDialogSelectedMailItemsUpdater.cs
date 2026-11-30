using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.Mail.Models;
using Game.Global.Mail.Views;
using Game.Global.SkinCenter;
using Game.Global.UI;
using Models.Models.Mail;

namespace Game.Global.Mail.Updaters
{
	public class MailDialogSelectedMailItemsUpdater : IUpdater
	{
		private readonly MailboxModel _mailboxModel;

		private readonly MailDialogModel _dialogModel;

		private readonly MailDialogView _view;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly MailViewDescriptions _mailViewDescriptions;

		private readonly IComponentInstantiateContent<MailDialogItemView> _itemContent;

		private readonly PointerButtonsItemModel _tooltipItemsModel;

		[TupleElementNames(new string[] { "content", "context", "count" })]
		private readonly List<ValueTuple<IDisposableContent<MailDialogItemView>, MailItemContext, int>> _items;

		private readonly List<MailItemContext> _contextsBuffer;

		private int _shownMailId;

		public MailDialogSelectedMailItemsUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, MailDialogView view, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<MailDialogItemView> itemContent, PointerButtonsItemModel tooltipItemsModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void Rebuild()
		{
		}

		private void RefreshDynamic()
		{
		}

		private void RefreshCount(int index)
		{
		}

		private static int GetDisplayedAmount(MailItemContext.Item item)
		{
			return 0;
		}

		private void ClearItems()
		{
		}
	}
}
