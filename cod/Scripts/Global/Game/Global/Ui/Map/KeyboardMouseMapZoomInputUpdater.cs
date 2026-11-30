using Core.Updater;
using UI;
using UnityEngine.InputSystem;

namespace Game.Global.UI.Map
{
	public class KeyboardMouseMapZoomInputUpdater : IUpdater
	{
		private readonly MapModel _mapModel;

		private readonly MapViewDescription _mapViewDescription;

		private readonly InputAction _zoomOut;

		private readonly InputAction _zoomIn;

		private readonly InputAction _pointerPosition;

		private readonly PointerButtonView _hoverArea;

		private readonly bool _hasHoverArea;

		public KeyboardMouseMapZoomInputUpdater(InputActions.BattleActions inputActions, MapModel mapModel, MapViewDescription mapViewDescription, PointerButtonView hoverArea = null)
		{
		}

		public void Update()
		{
		}
	}
}
