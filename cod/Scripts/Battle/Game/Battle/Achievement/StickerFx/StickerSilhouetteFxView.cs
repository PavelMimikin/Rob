using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Achievement.StickerFx
{
	[ExecuteAlways]
	public class StickerSilhouetteFxView : MonoBehaviour
	{
		private static readonly int _revealColorId;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private Color _hoveredColor;

		[SerializeField]
		[Range(0f, 1f)]
		private float _hoverWeight;

		private Material _materialInstance;

		private void OnDidApplyAnimationProperties()
		{
		}

		private void OnDestroy()
		{
		}

		private void ApplyWeight()
		{
		}

		private void EnsureMaterialInstance()
		{
		}

		private void ReleaseMaterialInstance()
		{
		}
	}
}
