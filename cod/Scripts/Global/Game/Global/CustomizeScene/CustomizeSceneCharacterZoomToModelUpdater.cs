using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Global.SkinCenter.UI.Models;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCharacterZoomToModelUpdater<T> : IUpdater
	{
		private readonly SkinCenterSceneModel _dialogModel;

		private readonly CustomizeSceneCharacterZoomView<T>[] _views;

		private readonly ZoomModel _zoomModel;

		private readonly Func<T> _getCameraType;

		private readonly EqualityComparer<T> _comparer;

		private T _cameraType;

		public CustomizeSceneCharacterZoomToModelUpdater(ZoomModel zoomModel, Func<T> getCameraType, params CustomizeSceneCharacterZoomView<T>[] views)
		{
		}

		public void Update()
		{
		}

		private float GetDefaultZoom(T cameraType)
		{
			return 0f;
		}
	}
}
