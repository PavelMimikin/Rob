using Game.Global.Sounds;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Achievement.StickerFx
{
	public class StickerFxView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rectTransform;

		[SerializeField]
		private Image _silhouette;

		[SerializeField]
		private Image _sticker;

		[SerializeField]
		private Image _shine;

		[SerializeField]
		private Image _glow;

		[SerializeField]
		private Image _shadow;

		[SerializeField]
		private Animator _animator;

		private static readonly int _unrevealedState;

		private static readonly int _applyState;

		private static readonly int _revealedState;

		private static readonly int _onState;

		private static readonly int _isHoveredId;

		private static readonly int _isPressedId;

		private bool _isHovered;

		private bool _isSelected;

		private int _hoverLayer;

		private int _pressLayer;

		[field: SerializeField]
		public UISoundEventView SoundEventView { get; private set; }

		public bool IsApplyPlaying
		{
			get
			{
				return false;
			}
		}

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		public void SetSprites(Sprite sticker, Sprite glowSdf)
		{
		}

		public void SetRevealed(bool isRevealed)
		{
		}

		public void PlayApply()
		{
		}

		public void SetHovered(bool isHovered)
		{
		}

		public void SetSelected(bool isSelected)
		{
		}

		private void PlayState(int stateHash)
		{
		}

		private bool IsAnimationFinished()
		{
			return false;
		}

		private bool IsLayerOn(int layer)
		{
			return false;
		}

		private void OnRectTransformDimensionsChange()
		{
		}

		private void ApplyGlowSdfSize()
		{
		}
	}
}
