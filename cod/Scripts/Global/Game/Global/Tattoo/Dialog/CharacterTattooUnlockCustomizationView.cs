using Game.Global.SkinCenter.Customization.Views;
using UnityEngine;

namespace Game.Global.Tattoo.Dialog
{
	public class CharacterTattooUnlockCustomizationView : MonoBehaviour
	{
		[Space]
		[SerializeField]
		private Renderer _headRenderer;

		[SerializeField]
		private Renderer _bodyRenderer;

		private MaterialPropertyBlock _materialPropertyBlock;

		private float _tattooUnlockAnimationProgress;

		[field: SerializeField]
		public CharacterCustomizationView CustomizationView { get; private set; }

		public void SetTattooSubsegments(Texture2D mask, int count)
		{
		}

		private void SetTattooSubsegments(Renderer tattooRenderer, Texture2D mask, int count)
		{
		}

		public void SetTattooUnlockProgress(float unlockProgress)
		{
		}

		private void UpdateRendererProperty(Renderer tattooRenderer, float unlockProgress)
		{
		}

		private void OnDisable()
		{
		}

		private void ResetRendererProperty(Renderer tattooRenderer)
		{
		}
	}
}
