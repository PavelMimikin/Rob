using System.Collections.Generic;
using Content.Disposable;
using Core.Pool;
using Core.Updater;

namespace Game.Global.ModalDialog.LayoutItems;

public class ModalLayoutItemsUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<(ModalLayoutItemModel Model, IDisposableContent<ItemLayoutDialogView> Content)> _items;

	private bool _hasPendingIcons;

	public ModalLayoutItemsUpdater Init(ModalLayoutItemsModel model, LayoutItemsModalDialogView view, ModalDialogComponentFactory componentFactory)
	{
		return null;
	}

	protected override void Dispose()
	{
	}

	protected override void OnUpdate()
	{
	}

	private bool RefreshIcons()
	{
		return false;
	}

	void IUpdater.Update()
	{
	}
}
