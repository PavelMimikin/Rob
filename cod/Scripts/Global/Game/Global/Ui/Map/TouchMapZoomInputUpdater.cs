using Core.Updater;
using UnityEngine.InputSystem;

namespace Game.Global.UI.Map
{
	public class TouchMapZoomInputUpdater : IUpdater
	{
		private readonly MapModel _mapModel;

		private readonly MapViewDescription _mapViewDescription;

		private readonly InputAction _zoomOut;

		private readonly InputAction _zoomIn;

		public TouchMapZoomInputUpdater(InputActions.BattleActions inputActions, MapModel mapModel, MapViewDescription mapViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
