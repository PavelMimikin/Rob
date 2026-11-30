using System;
using System.Collections.Generic;
using Cinemachine;
using Core.Updater;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneCameraBrainViewUpdater<TCameraType> : IUpdater where TCameraType : struct, Enum
	{
		private readonly ICameraBrainSceneViewAdapter<TCameraType> _adapter;

		private readonly Func<TCameraType> _getCameraType;

		private readonly EqualityComparer<TCameraType> _comparer;

		private float _startTransparencyHorizonLevel;

		private float _transparencyHorizonLevel;

		private TCameraType _wasCameraType;

		private CinemachineBlend _wasActiveBlend;

		private double _timeInBlend;

		public CustomizeSceneCameraBrainViewUpdater(ICameraBrainSceneViewAdapter<TCameraType> adapter, Func<TCameraType> getCameraType)
		{
		}

		public void Update()
		{
		}

		private void SetStartValues()
		{
		}

		private void UpdateViewValues()
		{
		}
	}
}
