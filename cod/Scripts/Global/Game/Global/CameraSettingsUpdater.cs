using Core.Updater;
using Game.Global.Settings;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Global
{
	public class CameraSettingsUpdater : IUpdater
	{
		private readonly InBattleSettingsModel _inBattleSettingsModel;

		private readonly UniversalAdditionalCameraData _cameraData;

		private readonly Volume[] _postProcessingVolumes;

		private readonly DepthOfField _depthOfField;

		public CameraSettingsUpdater(InBattleSettingsModel inBattleSettingsModel, UniversalAdditionalCameraData cameraData, Volume[] postProcessingVolumes, DepthOfField depthOfField)
		{
		}

		public void Update()
		{
		}
	}
}
