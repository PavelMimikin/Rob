using System;
using Core.Updater;
using UnityEngine.Rendering;

namespace Game.Global.SkinCenter.CharacterShadow
{
	public class CharacterShadowViewUpdater : IUpdater
	{
		private readonly CharacterShadowModel _characterShadowModel;

		private readonly Func<ICustomizationCharacterView> _getCharacterShadowView;

		private ICustomizationCharacterView _oldCustomizationCharacterView;

		private ShadowCastingMode _oldShadowCastingMode;

		public CharacterShadowViewUpdater(CharacterShadowModel characterShadowModel, Func<ICustomizationCharacterView> getCharacterShadowView)
		{
		}

		public void Update()
		{
		}
	}
}
