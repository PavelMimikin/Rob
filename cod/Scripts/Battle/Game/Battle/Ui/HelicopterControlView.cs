using Game.Battle.Ui.MoveDpad;
using UI;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class HelicopterControlView : MonoBehaviour
	{
		[field: SerializeField]
		public PointerButtonView LeavePointerButtonView { get; private set; }

		[field: SerializeField]
		public MoveDpadView LeftDpad { get; private set; }

		[field: SerializeField]
		public MoveDpadView RightDpad { get; private set; }

		[field: SerializeField]
		public PointerButtonView YawCCWButton { get; private set; }

		[field: SerializeField]
		public PointerButtonView YawCWButton { get; private set; }

		[field: SerializeField]
		public PointerButtonView ThrustUpButton { get; private set; }

		[field: SerializeField]
		public PointerButtonView ThrustDownButton { get; private set; }
	}
}
