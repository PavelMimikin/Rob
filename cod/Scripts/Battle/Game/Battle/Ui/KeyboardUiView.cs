using Game.Battle.Use;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class KeyboardUiView : BattleUiView
	{
		[field: Header("KeyboardUiView")]
		[field: SerializeField]
		public KeyboardUseView KeyboardUseView { get; private set; }

		[field: SerializeField]
		public KeyboardMouseBecomeRobberPanelView keyboardMouseBecomeRobberPanelView { get; private set; }

		[field: SerializeField]
		public KeyboardMouseCarSirenButtonView CarSirenView { get; set; }

		[field: SerializeField]
		public BollardButtonView BollardView { get; set; }

		[field: SerializeField]
		public Canvas BuffCanvas { get; private set; }
	}
}
