using System.Collections.Generic;
using Core.Updater;
using Game.Global.Settings;
using Game.Shared.Models.Screens;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Global.UI.Camera
{
	public class UiCameraRenderTypeViewUpdater : IUpdater
	{
		private readonly UiCameraCanvasView _view;

		private readonly Camera[] _baseCameras;

		private CameraRenderType _renderType;

		public UiCameraRenderTypeViewUpdater(InBattleSettingsModel inBattleSettingsModel, UiCameraCanvasView view, List<IScreenModel> nonBlurrableScreens, params Camera[] baseCameras)
		{
		}

		public void Update()
		{
		}

		private CameraRenderType GetCameraRenderType()
		{
			return CameraRenderType.Base;
		}
	}
}
