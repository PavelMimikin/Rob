using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.ModalDialog.Countdown
{
	public class ModalCountdownView : MonoBehaviour
	{
		[SerializeField]
		private StateElementBase _countdownState;

		[SerializeField]
		private GameObject _countdownGameObject;

		[field: SerializeField]
		public DateView DateView { get; private set; }

		public void SetState(ModalCountdownState state)
		{
		}

		public void SetActive(bool isActive)
		{
		}
	}
}
