using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.CharacterShadow;
using Game.Global.SkinCenter.UI.Models;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterCharacterShadowModelUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly CharacterShadowModel _maleShadow;

		private readonly CharacterShadowModel _femaleShadow;

		private readonly ShadowModel _shadowModel;

		private CharacterSexDescription _lastSex;

		public SkinCenterCharacterShadowModelUpdater(ShadowModel shadowModel, CharacterShadowModel maleShadow, CharacterShadowModel femaleShadow)
		{
		}

		public void Update()
		{
		}
	}
}
