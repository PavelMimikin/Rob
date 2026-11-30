using ColorTheme;
using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.UI;

namespace Game.Battle.Markers
{
	public class MarkerView : MonoBehaviour, IComponentContent
	{
		[Header("General")]
		[SerializeField]
		private CanvasGroup _group;

		[SerializeField]
		private RectTransform _rectTransform;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private GraphicsPalette _imagePalette;

		[SerializeField]
		private GameObject _arrowGameobject;

		[SerializeField]
		private GraphicsPalette _backgroundPalette;

		[Header("Distance View")]
		[SerializeField]
		private LocalizeStringEvent _distanceLoc;

		[SerializeField]
		private GameObject _distanceContainer;

		[SerializeField]
		private float _activeDistanceContainerAngle;

		[Header("Blink Animation")]
		[SerializeField]
		protected Animation _blinkAnimation;

		[SerializeField]
		private AnimationClip _oneShotAnimation;

		[SerializeField]
		private AnimationClip _loopAnimation;

		[SerializeField]
		private GraphicsPalette _blinkPalette;

		[SerializeField]
		private Image _blink;

		[Header("Glow Animation")]
		[SerializeField]
		protected Animation _glowAnimation;

		[SerializeField]
		private GraphicsPalette _glowPalette;

		private bool _isInited;

		private bool _hasDistanceView;

		private RectTransform _arrowTransform;

		private Variable<int> _distanceVariable;

		private RectTransform _distanceContainerTransform;

		private RectTransform _distanceLabelTransform;

		private Vector2 _distanceContainerSize;

		private bool _blinkAnimationIsPlaying;

		private bool _glowAnimationIsPlaying;

		public float Alpha
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		public void ShowArrow(bool isActive)
		{
		}

		public void SetIcon(Sprite sprite, PaletteColor color)
		{
		}

		public void SetPosition(Vector2 position)
		{
		}

		public void SetDistance(int distance)
		{
		}

		public void SetDistanceVisible(bool isVisible)
		{
		}

		public void SetScale(float scale)
		{
		}

		public void SetBackgroundScale(float scale)
		{
		}

		public void SetIconScale(float scale)
		{
		}

		public void SetArrowRotate(float angle)
		{
		}

		public void PlayBlinkAnimation(PaletteColor color, bool isLooped)
		{
		}

		public void StopBlinkAnimation()
		{
		}

		public void PlayGlowAnimation(PaletteColor paletteColor)
		{
		}

		public void StopGlowAnimation()
		{
		}

		public void SetBackground(PaletteColor color)
		{
		}

		public void ResetOnDisposeContent()
		{
		}

		private void OnDisable()
		{
		}
	}
}
