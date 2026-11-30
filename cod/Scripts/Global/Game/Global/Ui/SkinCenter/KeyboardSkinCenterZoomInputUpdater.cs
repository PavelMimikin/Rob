using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.UI.Camera;

namespace Game.Global.UI.SkinCenter
{
	public class KeyboardSkinCenterZoomInputUpdater : IUpdater
	{
		private readonly ZoomModel _zoomModel;

		private readonly InputActions.BattleActions _inputActions;

		private readonly CameraHoverInputView _cameraHoverInputView;

		public KeyboardSkinCenterZoomInputUpdater(ZoomModel zoomModel, InputActions.BattleActions inputActions, CameraHoverInputView cameraHoverInputView)
		{
		}

		public void Update()
		{
		}
	}
}
