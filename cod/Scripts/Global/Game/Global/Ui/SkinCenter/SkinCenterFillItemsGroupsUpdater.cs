using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterFillItemsGroupsUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterContextsModel _contextsModel;

		private readonly ScrollWithStickyHeadersView _scrollWithStickyHeadersView;

		private readonly IComponentInstantiateContent<SkinCenterItemView> _itemContent;

		private readonly Dictionary<GridWithStickyHeaderView, List<IDisposableContent<SkinCenterItemView>>> _contents;

		public SkinCenterFillItemsGroupsUpdater(SkinCenterSceneModel skinCenterSceneModel, SkinCenterContextsModel contextsModel, ScrollWithStickyHeadersView scrollWithStickyHeadersView, IComponentInstantiateContent<SkinCenterItemView> itemContent, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
