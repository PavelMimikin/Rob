using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Pool;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Mail.Models;
using Game.Global.Mail.Views;
using Game.Global.Models;
using Game.Global.SkinCenter;
using Game.Global.UI;
using Game.UI;
using Models.Models.Mail;

namespace Game.Global.Mail.Updaters
{
	public class MailDialogListMailsViewUpdater : IUpdater
	{
		private struct MailComparer : IComparer<int>
		{
			public MailboxModel MailboxModel;

			public int Compare(int a, int b)
			{
				return 0;
			}
		}

		private readonly MailboxModel _mailboxModel;

		private readonly MailDialogModel _dialogModel;

		private readonly MailDialogView _dialogView;

		private readonly ClickableItemsModel<int> _clickableItemsModel;

		private readonly IComponentInstantiateContent<MailDialogListItemView> _listItemContent;

		private readonly IComponentInstantiateContent<MailDialogItemView> _itemContent;

		private readonly IComponentInstantiateContent<MailDialogMoreItemsView> _moreItemsContent;

		private readonly IComponentInstantiateContent<LogDateView> _dateContent;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly MailAttachmentOwnedSkins _ownedSkins;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly RegionUserModel _regionUserModel;

		private readonly INow _now;

		private readonly UpdaterPool _updaterPool;

		private readonly DateTime _nowDate;

		[TupleElementNames(new string[] { "content", "updaters", "disposable" })]
		private readonly Dictionary<int, ValueTuple<IDisposableContent<MailDialogListItemView>, List<IUpdater>, IRegisterDisposable>> _items;

		private readonly List<IDisposableContent<LogDateView>> _dateHeaders;

		private readonly List<int> _removeBuffer;

		private readonly List<int> _sortBuffer;

		private readonly MailComparer _mailComparer;

		private bool _needSync;

		public MailDialogListMailsViewUpdater(MailboxModel mailboxModel, MailDialogModel dialogModel, MailDialogView dialogView, ClickableItemsModel<int> clickableItemsModel, IComponentInstantiateContent<MailDialogListItemView> listItemContent, IComponentInstantiateContent<MailDialogItemView> itemContent, IComponentInstantiateContent<MailDialogMoreItemsView> moreItemsContent, IComponentInstantiateContent<LogDateView> dateContent, SkinCenterModel skinCenterModel, MailAttachmentOwnedSkins ownedSkins, GlobalScreenContent globalScreenContent, RegionUserModel regionUserModel, INow now, UpdaterPool updaterPool, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void TryRefillViews()
		{
		}

		private MailDialogView.MailListState GetListState()
		{
			return MailDialogView.MailListState.Normal;
		}

		private void RemoveStaleViews()
		{
		}

		private void AddMissingViews()
		{
		}

		private void SortItemViews()
		{
		}

		private void ClearDateHeaders()
		{
		}

		private void Clear()
		{
		}
	}
}
