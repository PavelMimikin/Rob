using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Realm
{
	public class ConfiscationPopupView : MonoBehaviour
	{
		[SerializeField]
		private TextLabel<int> _time;

		[field: SerializeField]
		public GameObject BlurGameObject { get; set; }

		[field: SerializeField]
		public HoldPointerButtonView ButtonView { get; private set; }

		[field: SerializeField]
		public EnumStateElement<TimeState> TimeState { get; private set; }

		[field: SerializeField]
		public ToggleStateView ToggleView { get; private set; }

		public void SetResettingTime(long time)
		{
		}
	}
}
