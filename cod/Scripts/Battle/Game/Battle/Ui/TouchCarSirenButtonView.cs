using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class TouchCarSirenButtonView : MonoBehaviour, ISirenView
	{
		private const int _activeState = 1;

		private const int _inactiveState = 0;

		[SerializeField]
		private Animation _effentAnimation;

		[SerializeField]
		private StateGroup _state;

		[field: SerializeField]
		public PointerButtonView ButtonView { get; set; }

		public void SetSiren(bool isOn)
		{
		}
	}
}
