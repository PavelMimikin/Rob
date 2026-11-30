using System;
using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.Scene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterRotationSceneModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly CharacterRotationModel _characterRotationModel;

		private readonly SkinCenterSceneView _sceneView;

		public SkinCenterRotationSceneModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView view)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetRotation(SkinCenterTab tab)
		{
			return default(ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView>);
		}

		private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetCharacterRotation(CharacterSexDescription sexDescription)
		{
			return default(ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView>);
		}

		private ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView> GetPackPreviewRotation()
		{
			return default(ValueTuple<CustomizeSceneRotationModel, ICustomizeSceneRotationView>);
		}
	}
}
