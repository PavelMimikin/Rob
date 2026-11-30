using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Common;
using Game.Global.Mail.Models;
using Game.Global.Mail.Views;
using Game.Global.SkinCenter;
using Models.Models.Mail;

namespace Game.Global.Mail.Updaters
{
	public class MailDialogListMailItemsUpdater : UpdaterPoolItem, IUpdater
	{
		[TupleElementNames(new string[] { "content", "context" })]
		private readonly List<ValueTuple<IDisposableContent<MailDialogItemView>, MailItemContext>> _items;

		private readonly List<int> _unclaimedIndices;

		private readonly List<MailItemContext> _allContexts;

		private MailDialogListItemView _listItemView;

		private SkinCenterModel _skinCenterModel;

		private GlobalScreenContent _globalScreenContent;

		private MailViewDescriptions _mailViewDescriptions;

		private IComponentInstantiateContent<MailDialogItemView> _itemContent;

		private IComponentInstantiateContent<MailDialogMoreItemsView> _moreItemsContent;

		private ulong _claimedMask;

		private IDisposableContent<MailDialogMoreItemsView> _moreItems;

		public MailDialogListMailItemsUpdater Init(MailModel mail, MailDialogListItemView listItemView, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<MailDialogItemView> itemContent, IComponentInstantiateContent<MailDialogMoreItemsView> moreItemsContent)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void RefreshIcons()
		{
		}

		private void Render()
		{
		}

		private int CalculateVisibleCount(List<int> unclaimedIndices)
		{
			return 0;
		}

		private void ClearViews()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
