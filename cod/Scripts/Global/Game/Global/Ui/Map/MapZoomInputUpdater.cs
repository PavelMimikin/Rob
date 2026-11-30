using Core.Updater;
using Game.Shared.Models;
using UI;
using UnityEngine.InputSystem;

namespace Game.Global.UI.Map
{
	public class MapZoomInputUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly MapModel _mapModel;

		private readonly MapViewDescription _mapViewDescription;

		private readonly InputAction _zoomOut;

		private readonly InputAction _zoomIn;

		private readonly InputAction _pointerPosition;

		private readonly IUpdater _zoomInUpdater;

		private readonly IUpdater _zoomOutUpdater;

		public MapZoomInputUpdater(InputActions.BattleActions inputActions, GlobalUISoundModel uiSoundModel, MapModel mapModel, ClickButtonView zoomIn, ClickButtonView zoomOut, MapViewDescription mapViewDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateZoomInputActions()
		{
		}

		private void OnZoomIn()
		{
		}

		private void OnZoomOut()
		{
		}

		private void OnZoom(bool zoomIn)
		{
		}
	}
}
