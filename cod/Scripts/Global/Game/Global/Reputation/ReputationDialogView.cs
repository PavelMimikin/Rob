using Game.Global.ModalDialog.Button;
using Game.Global.Notification;
using Game.Global.Prison;
using Game.Global.Rare;
using Game.Global.SkinCenter.UI.Views;
using Game.Global.UI.BlackScreen;
using Game.Global.UI.Camera;
using Kefir.InspectorAttributes;
using Models.References.Inventory;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.Reputation
{
	public class ReputationDialogView : MonoBehaviour
	{
		[Space]
		[SerializeField]
		private TextLabel<int> _buttonGetText;

		[SerializeField]
		private TextLabel<int> _buttonDisableGetText;

		[SerializeField]
		private TextLabel<int> _buttonReceiveText;

		[SerializeField]
		private TextLabel<int> _buttonDisableReceiveText;

		[field: SerializeField]
		public CompositeButtonView BackHintCompositeButton { get; private set; }

		[field: SerializeField]
		public ToggleStateView ClothesToggle { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ButtonPrevious { get; private set; }

		[field: SerializeField]
		public CompositeButtonView ButtonNext { get; private set; }

		[field: Header("Info")]
		[field: SerializeField]
		public EnumStateElement<RarityItem> Rare { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent NameText { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent DescriptionText { get; private set; }

		[field: TooltipIcon("Выводит название сета наград. Задается в TattooViewDescriptions.", null)]
		[field: SerializeField]
		public LocalizeStringEvent NameSetText { get; private set; }

		[field: SerializeField]
		public ButtonView ButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView InfoButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView SkinCenterButton { get; private set; }

		[field: SerializeField]
		public GameObject ReadyObject { get; private set; }

		[field: SerializeField]
		public GameObject PrisonCondition { get; private set; }

		[field: Space]
		[field: SerializeField]
		public TextLabel<int, int> ProgressText { get; private set; }

		[field: Header("Contexts")]
		[field: SerializeField]
		public Transform Container { get; private set; }

		[field: SerializeField]
		public TermImprisonmentView TermImprisonmentView { get; private set; }

		[field: SerializeField]
		public ScrollRect ScrollRect { get; private set; }

		[field: SerializeField]
		public ClickButtonView FinalRewardButton { get; private set; }

		[field: SerializeField]
		public RareView FinalRewardRare { get; private set; }

		[field: SerializeField]
		public PersonalNotificationView Notification { get; private set; }

		[field: Header("BlackScreen")]
		[field: SerializeField]
		public BlackScreenView BlackScreen { get; private set; }

		[field: Header("Gender")]
		[field: SerializeField]
		public SkinCenterGenderToggleSwitchView GenderToggleSwitch { get; private set; }

		[field: SerializeField]
		public SkinCenterContainerView LoadingIndicator { get; private set; }

		[field: SerializeField]
		public CameraDragInputView DragInputView { get; private set; }

		[field: SerializeField]
		public CameraClickInputView ClickInputView { get; private set; }

		public void SetTattooGrade(int tattooGrade, bool isActive, bool isTattoo)
		{
		}
	}
}
