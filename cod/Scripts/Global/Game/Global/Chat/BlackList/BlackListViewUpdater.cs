using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.UI;

namespace Game.Global.Chat.BlackList
{
	public class BlackListViewUpdater : IUpdater
	{
		private readonly long[] _wasPublicIds;

		private readonly long[] _publicIds;

		private readonly IDisposableContent<BlackListItemView>[] _views;

		private readonly IComponentInstantiateContent<BlackListItemView> _template;

		private readonly BlackListDialogView _view;

		private readonly BlackListModel _blackListModel;

		private readonly ClickableItemsModel<long> _clickablePublicIds;

		private int _wasCount;

		public BlackListViewUpdater(IComponentInstantiateContent<BlackListItemView> template, BlackListDialogView view, BlackListModel blackListModel, ClickableItemsModel<long> clickablePublicIds, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RefreshValues(int count)
		{
		}

		private void RefreshCount(int count)
		{
		}

		private void RefreshPublicIds(out int count)
		{
			count = default(int);
		}
	}
}
