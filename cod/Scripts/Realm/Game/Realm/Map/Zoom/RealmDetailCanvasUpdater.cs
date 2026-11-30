using Core.Updater;
using Game.Realm.Detail;
using Game.Realm.Sectors;

namespace Game.Realm.Map.Zoom
{
	public class RealmDetailCanvasUpdater : IUpdater
	{
		private readonly RealmMapCanvas _canvasView;

		private readonly RealmDetailModel _detailModel;

		private bool? _needShow;

		private bool? _isActive;

		public RealmDetailCanvasUpdater(RealmMapCanvas canvasView, RealmDetailModel detailModel)
		{
		}

		public void Update()
		{
		}

		private void Show(bool value)
		{
		}
	}
}
