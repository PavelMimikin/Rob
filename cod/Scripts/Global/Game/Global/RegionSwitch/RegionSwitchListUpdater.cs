using System.Collections.Generic;
using Content.Disposable;
using Core.Pool;
using Core.Updater;
using Game.Global.ModalDialog;

namespace Game.Global.RegionSwitch
{
	public class RegionSwitchListUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IDisposableContent<RegionEntryView>> _entries;

		private readonly List<int> _lastPings;

		private RegionSwitchListModel _model;

		private RegionSwitchListView _view;

		private ModalDialogComponentFactory _modalDialogComponentFactory;

		public RegionSwitchListUpdater Init(RegionSwitchListView view, RegionSwitchListModel model, ModalDialogComponentFactory modalDialogComponentFactory)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
