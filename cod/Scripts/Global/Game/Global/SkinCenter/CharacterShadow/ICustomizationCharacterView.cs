using UnityEngine.Rendering;

namespace Game.Global.SkinCenter.CharacterShadow
{
	public interface ICustomizationCharacterView
	{
		void UpdateShadows(ShadowCastingMode shadowCastingMode);

		void SetRendererActiveStates(bool isActive, bool isLight);
	}
}
