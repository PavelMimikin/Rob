using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.UI.Camera;

namespace Game.Global.SkinCenter.UI.Inputs
{
	public class TouchSkinCenterZoomInputUpdater : IUpdater
	{
		private readonly ZoomModel _zoomModel;

		private readonly CameraDragInputView _dragInputView;

		private bool _wasZooming;

		private float _wasFingersDistance;

		public TouchSkinCenterZoomInputUpdater(ZoomModel zoomModel, CameraDragInputView dragInputView)
		{
		}

		public void Update()
		{
		}
	}
}
