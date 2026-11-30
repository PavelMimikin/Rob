using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class KeyboardMouseCarSirenButtonView : MonoBehaviour, ISirenView
	{
		private const int _activeState = 1;

		private const int _inactiveState = 0;

		[SerializeField]
		private StateGroup _active;

		public void SetSiren(bool isOn)
		{
		}
	}
}
