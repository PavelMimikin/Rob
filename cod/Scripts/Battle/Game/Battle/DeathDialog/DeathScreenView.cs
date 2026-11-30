using ColorTheme;
using Game.Global.ModalDialog.Button;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.DeathDialog
{
	public class DeathScreenView : MonoBehaviour
	{
		private static readonly int _grayscale;

		private static readonly int _blurredImageBlend;

		private static readonly int _useTextureAlpha;

		[SerializeField]
		private LocalizeStringEvent _title;

		[SerializeField]
		private LocalizeStringEvent _description;

		[SerializeField]
		private TMP_Text[] _nicknameTexts;

		[SerializeField]
		private TMP_Text _contextMenuNicknameText;

		[SerializeField]
		private StateElementBase _nicknameState;

		[SerializeField]
		private StateElementBase _interactiveState;

		[SerializeField]
		private PaletteColor _toPaletteColor;

		[SerializeField]
		private Material _grayscaleMaterial;

		[SerializeField]
		private GameObject _screenShootTypeContainer;

		[SerializeField]
		private float _toBlur;

		[SerializeField]
		private Material _blurredMaterial;

		[SerializeField]
		private GameObject _uiBlurTypeContainer;

		private Material _instantBlurredMaterial;

		private Material _instantGrayscaleMaterial;

		[field: Header("Main")]
		[field: SerializeField]
		public ClickableButtonWithLoadingView[] Buttons { get; private set; }

		[field: SerializeField]
		public EnumStateElement<DeathScreenModel.DeathType> DeathTypeState { get; private set; }

		[field: SerializeField]
		public TextLabel<long> AutoTime { get; private set; }

		[field: SerializeField]
		public TextLabel<long> CooldownTime { get; private set; }

		[field: SerializeField]
		public GameObject AutoTimeContent { get; private set; }

		[field: SerializeField]
		public GameObject CooldownTimeContent { get; private set; }

		[field: Header("Tips")]
		[field: SerializeField]
		public GameObject KilledByCopTips { get; private set; }

		[field: Header("Context menu")]
		[field: SerializeField]
		public ClickButtonView ContextMenuButton { get; private set; }

		[field: SerializeField]
		public RectTransform ContextMenuContainer { get; private set; }

		[field: SerializeField]
		public ButtonView ReportButton { get; private set; }

		[field: SerializeField]
		public ButtonView AddToBlackListButton { get; private set; }

		[field: SerializeField]
		public ButtonView RemoveFromBlackListButton { get; private set; }

		[field: Header("ScreenShoot with grayscale")]
		[field: SerializeField]
		public RawImage ScreenBg { get; private set; }

		[field: Header("UIBlur with grayscale")]
		[field: SerializeField]
		public Image UIBlurBg { get; private set; }

		public void SetTitle(LocalizedString title)
		{
		}

		public void SetDescription(LocalizedString description)
		{
		}

		public void ShowNickname(string nickname, string contextMenuNickname)
		{
		}

		public void HideNickname()
		{
		}

		public void SetScreenShootWithGrayscaleType()
		{
		}

		public void SetUIBlurWithGrayscaleType()
		{
		}

		public void SetGrayscale(float value)
		{
		}

		public void SetBlur(float value)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
