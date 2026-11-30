using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanShowdown
{
	public class ClanShowdownIconUiView : MonoBehaviour
	{
		[SerializeField]
		private StateElementBase _timerState;

		[SerializeField]
		private Animation _animation;

		[field: SerializeField]
		public DateView Timer { get; private set; }

		public void SetALittleTimeLeft(bool value)
		{
		}

		public void PlayBlinkAnim()
		{
		}

		public void StopBlinkAnim()
		{
		}
	}
}
