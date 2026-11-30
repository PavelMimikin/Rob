using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.UI
{
	public class AppointmentNotificationView : MonoBehaviour, INotificationView
	{
		public enum IconState
		{
			Attack = 0,
			Defence = 1,
			Bet = 2
		}

		[SerializeField]
		private TextMeshProUGUI _text;

		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private StateElementBase _isWinState;

		[SerializeField]
		private EnumStateElement<IconState> _iconState;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public void SetMessage(string text, bool isWin, IconState iconState)
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void Reset()
		{
		}
	}
}
