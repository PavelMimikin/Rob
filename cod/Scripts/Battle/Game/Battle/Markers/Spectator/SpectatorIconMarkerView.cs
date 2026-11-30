using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Markers.Spectator
{
	public class SpectatorIconMarkerView : MonoBehaviour
	{
		[SerializeField]
		private Animation _attentionAnimation;

		[SerializeField]
		private StateGroup _iconState;

		public void SetState(SpectatorState state)
		{
		}

		public void ResetView()
		{
		}
	}
}
