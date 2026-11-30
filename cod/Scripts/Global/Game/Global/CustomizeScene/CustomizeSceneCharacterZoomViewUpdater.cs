using System;
using System.Collections.Generic;
using Core.Updater;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCharacterZoomViewUpdater<T> : IUpdater
	{
		private readonly CustomizeSceneCharacterZoomView<T> _view;

		private readonly ZoomModel _zoomModel;

		private readonly Func<T> _getCameraType;

		private readonly EqualityComparer<T> _comparer;

		private T _cameraType;

		public CustomizeSceneCharacterZoomViewUpdater(CustomizeSceneCharacterZoomView<T> view, ZoomModel zoomModel, Func<T> getCameraType)
		{
		}

		public void Update()
		{
		}
	}
}
