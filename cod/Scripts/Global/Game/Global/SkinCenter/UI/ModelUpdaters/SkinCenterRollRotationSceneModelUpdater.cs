using System;
using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.Scene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterRollRotationSceneModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneView _sceneView;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly CharacterRotationModel _rollCharacterRotationModel;

		public SkinCenterRollRotationSceneModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView sceneView)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetRotation(SkinCenterTab tab)
		{
			return default(ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView>);
		}
	}
}
