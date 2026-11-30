using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Achievement.StickerFx
{
	[ExecuteAlways]
	public class StickerGlowFxView : MonoBehaviour
	{
		private static readonly int _glowColorId;

		private static readonly int _outlineWidthId;

		private static readonly int _glowRadiusId;

		private static readonly int _glowFalloffId;

		private static readonly int _glowIntensityId;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private StickerGlowState _hidden;

		[SerializeField]
		private StickerGlowState _hovered;

		[SerializeField]
		private StickerGlowState _pressed;

		[SerializeField]
		[Range(0f, 1f)]
		private float _hoverWeight;

		[SerializeField]
		[Range(0f, 1f)]
		private float _pressWeight;

		private Material _materialInstance;

		private void OnDidApplyAnimationProperties()
		{
		}

		private void OnDestroy()
		{
		}

		private void ApplyWeights()
		{
		}

		private float Blend(float hidden, float hovered, float pressed)
		{
			return 0f;
		}

		private void EnsureMaterialInstance()
		{
		}

		private void ReleaseMaterialInstance()
		{
		}
	}
}
