using ColorTheme;
using Game.Battle.Entities.BattleCharacter.Stats;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.EntityModel.BattleCharacter.Stats
{
	[RequireComponent(typeof(RectTransform))]
	public class CharacterOverlayStatView : MonoBehaviour
	{
		public enum VisibleState
		{
			Default = 0,
			Hide = 1,
			ArrowLeft = 2,
			ArrowRight = 3,
			ArrowUp = 4,
			ArrowDown = 5,
			ArrowLeftStatus = 6,
			ArrowRightStatus = 7,
			ArrowUpStatus = 8,
			ArrowDownStatus = 9
		}

		[SerializeField]
		private AnimationCurve _scaleByDistance;

		[SerializeField]
		private StateElementBase _visibleState;

		[SerializeField]
		private StateElementBase _statusState;

		[SerializeField]
		private CanvasGroup _nicknameContainerCanvasGroup;

		[Header("Party")]
		[SerializeField]
		private GameObject _partyIndicator;

		[SerializeField]
		private GraphicsPalette _partyIndicatorPalette;

		[SerializeField]
		private GameObject _nickname;

		[SerializeField]
		private GraphicsPalette _nicknamePalette;

		[SerializeField]
		private PaletteColor _nicknameDefaultColor;

		[Header("Voice")]
		[SerializeField]
		private GameObject _voiceIndicator;

		[Header("Overlay")]
		[SerializeField]
		private Image _progress;

		[SerializeField]
		private TweenGroup _reviveGlowAnimation;

		[SerializeField]
		private float _reviveGlowAnimTime;

		[SerializeField]
		private TweenGroup _bribeAmountChangeAnimation;

		private RectTransform _rectTransform;

		private bool _nicknameVisible;

		private bool _indicatorVisible;

		private bool? _isVoiceIndicatorVisible;

		private PaletteColor _nicknameColor;

		private float _nicknameContainerAlpha;

		private long _bribeAmount;

		[field: Header("Nickname")]
		[field: SerializeField]
		private TextLabel<string, string> Nickname { get; set; }

		[Header("Bribe")]
		[field: SerializeField]
		private TextLabel<Money> BribeAmountText { get; set; }

		public float ReviveGlowDuration
		{
			get
			{
				return 0f;
			}
		}

		private RectTransform RectTransform
		{
			get
			{
				return null;
			}
		}

		public void SetVisibleState(VisibleState state)
		{
		}

		public void SetPosition(Vector2 anchoredPosition)
		{
		}

		public void SetScaleOnDistance(float distance)
		{
		}

		public void ClearScaleOnDistance()
		{
		}

		public void Reset()
		{
		}

		public void SetProgress(float progress)
		{
		}

		public void SetStatus(CharacterStatus status)
		{
		}

		public void SetReviveGlowProgress(float progress)
		{
		}

		private void ResetReviveGlow()
		{
		}

		public void SetNickname(string clanTag, string nickname, bool nicknameVisible, bool indicatorVisible, PaletteColor color, float nicknameContainerAlpha)
		{
		}

		public void SetVoiceChatIndicator(bool isVoiceIndicatorVisible)
		{
		}

		public void SetBribeAmount(Money amount)
		{
		}
	}
}
