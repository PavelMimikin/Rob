using Game.Battle.Ui.Look;
using Game.Battle.Ui.MoveDpad;
using Game.Battle.Use;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class TouchUiView : BattleUiView
	{
		[field: Header("TouchUiView")]
		[field: SerializeField]
		public MoveDpadView MoveDpadView { get; private set; }

		[field: SerializeField]
		public LookView LookView { get; private set; }

		[field: SerializeField]
		public PointerButtonView BtShotLeft { get; private set; }

		[field: SerializeField]
		public PointerButtonView BtShotRight { get; private set; }

		[field: SerializeField]
		public LookView BtShotRightLookView { get; private set; }

		[field: SerializeField]
		public StateGroup BtShotActiveState { get; private set; }

		[field: SerializeField]
		public TouchReloadButtonView WeaponReloadButtonView { get; private set; }

		[field: SerializeField]
		public PointerButtonView AimButtonView { get; private set; }

		[field: SerializeField]
		public StateElementBase CrouchButtonState { get; private set; }

		[field: SerializeField]
		public StateElementBase AimButtonState { get; private set; }

		[field: SerializeField]
		public StateGroup ActiveItemStateGroup { get; private set; }

		[field: SerializeField]
		public TouchUseView TouchUseView { get; private set; }

		[field: SerializeField]
		public CarControlView CarControlView { get; private set; }

		[field: SerializeField]
		public ClickButtonView MapView { get; private set; }

		[field: SerializeField]
		public ClickButtonView SideMenuView { get; private set; }

		[field: SerializeField]
		public StateGroup RechargeButtonActiveStateGroup { get; private set; }

		[field: SerializeField]
		public PointerButtonView LeaveHideObjectButton { get; private set; }

		[field: SerializeField]
		public PointerButtonView SurrenderButtonView { get; private set; }

		[field: SerializeField]
		public PointerButtonView SurrenderOrderButtonView { get; private set; }

		[field: SerializeField]
		public TouchBecomeRobberPanelView BecomeRobberPanelView { get; private set; }

		[field: SerializeField]
		public TouchCarSirenButtonView CarSirenView { get; set; }

		[field: SerializeField]
		public BollardButtonView BollardView { get; set; }

		[field: SerializeField]
		public ClickButtonView BtPingMarkView { get; private set; }

		[field: SerializeField]
		public HelicopterControlView HelicopterControlView { get; private set; }

		[field: SerializeField]
		public StateGroup AimShoulderStateGroup { get; private set; }

		[field: SerializeField]
		public TouchVoiceChatButtonView VoiceChat { get; private set; }

		[field: SerializeField]
		public CanvasGroup DynamicInfoCanvas { get; private set; }
	}
}
