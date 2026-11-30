using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Game.UI;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanRequestsContainerUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanDialogModel _dialogModel;

		private readonly ISetNow _now;

		private readonly ClickableItemsModel<int> _requestAcceptsClickableModel;

		private readonly ClickableItemsModel<int> _requestDeclinesClickableModel;

		private readonly ClanRequestsContainerView _view;

		private readonly IComponentInstantiateContent<ClanRequestLineView> _clanRequestLineContent;

		private readonly ClanLocalization _clanLocalization;

		private readonly Dictionary<int, IDisposableContent<ClanRequestLineView>> _views;

		private readonly HashSet<int> _activeRequestIndexes;

		private readonly List<int> _notActiveRequestIndexes;

		public ClanRequestsContainerUpdater(ClanModel clanModel, ClanDialogModel dialogModel, ISetNow now, ClickableItemsModel<int> requestAcceptsClickableModel, ClickableItemsModel<int> requestDeclinesClickableModel, ClanRequestsContainerView view, IComponentInstantiateContent<ClanRequestLineView> clanRequestLineContent, ClanLocalization clanLocalization, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
