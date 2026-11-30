using System.Collections.Generic;
using Cinemachine;
using Core;
using Core.Updater;

namespace CinemachineTPSO
{
	public class MixingCameraBlendUpdater : IUpdater
	{
		private readonly MixingCamera _mixingCamera;

		private readonly CinemachineBlenderSettings _blenderSettings;

		private readonly CinemachineBlendDefinition _defaultBlend;

		private readonly Dictionary<CinemachineVirtualCameraBase, int> _indexesByCamera;

		private readonly Dictionary<int, string> _namesByIndex;

		private readonly TimelineList<CameraBlendData> _blendList;

		private readonly float[] _weights;

		private readonly MixingCameraBlendModel _mixingCameraBlendModel;

		private readonly int _camerasCount;

		private CinemachineVirtualCameraBase _targetCamera;

		public MixingCameraBlendUpdater(MixingCamera mixingCamera, MixingCameraBlendModel mixingCameraBlendModel, CinemachineBlenderSettings blenderSettings, CinemachineBlendDefinition defaultBlend)
		{
		}

		public void Update()
		{
		}

		private void FillWeights()
		{
		}

		private void GetWeight(float[] weights)
		{
		}

		private void EvaluateBlend(float deltaTime)
		{
		}

		private void ActivateCamera(CinemachineVirtualCameraBase camera, bool needBlend)
		{
		}
	}
}
