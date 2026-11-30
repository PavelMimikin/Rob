using TMPro;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class SurrenderView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI timer;

		[SerializeField]
		private StateGroup state;

		private long _oldSec;

		public void SetState(SurrenderState newState)
		{
		}

		public void SetTime(long time)
		{
		}
	}
}
