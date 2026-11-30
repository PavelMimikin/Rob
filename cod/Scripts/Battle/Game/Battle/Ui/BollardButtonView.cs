using TMPro;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class BollardButtonView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI timer;

		[SerializeField]
		private StateGroup _state;

		[SerializeField]
		private TweenAnimation _showAnimBlink;

		private long _oldSec;

		public void SetState(BollardButtonState value)
		{
		}

		public void ResetAnimation()
		{
		}

		public void SetTime(long time)
		{
		}
	}
}
