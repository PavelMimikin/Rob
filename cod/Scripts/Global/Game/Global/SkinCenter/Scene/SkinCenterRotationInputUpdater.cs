using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.UI.Camera;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterRotationInputUpdater : IUpdater
	{
		private readonly CameraClickInputView _clickInputView;

		private readonly CameraDragInputView _dragInputView;

		private readonly SceneRotationInputModel _sceneRotationInputModel;

		private bool _wasDragged;

		private Vector2 _lastDragPosition;

		private Vector2 _lastDelta;

		public SkinCenterRotationInputUpdater(CameraClickInputView clickInputView, CameraDragInputView dragInputView, SceneRotationInputModel sceneRotationInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
