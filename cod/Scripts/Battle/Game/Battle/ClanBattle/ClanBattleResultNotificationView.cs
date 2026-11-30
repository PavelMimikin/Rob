using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleResultNotificationView : MonoBehaviour
	{
		public enum State
		{
			None = 0,
			Win = 1,
			Loose = 2,
			Battle = 3
		}

		[SerializeField]
		private Animation _winAnimation;

		[SerializeField]
		private Animation _lossAnimation;

		[SerializeField]
		private TweenGroup _battleAnimation;

		[SerializeField]
		private StateGroup _stateGroup;

		private State? _lastState;

		public void SetState(State state)
		{
		}

		private void PlayAnimation(State state)
		{
		}
	}
}
