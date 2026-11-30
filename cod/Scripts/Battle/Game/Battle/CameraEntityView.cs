using Game.Battle.Entities.Player.BattleAssistance;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle
{
	public class CameraEntityView : MonoBehaviour
	{
		[SerializeField]
		private StateGroup _state;

		[SerializeField]
		private TweenGroup _tweenGroup;

		[field: SerializeField]
		public BoxCollider TargetCollider { get; private set; }

		[field: SerializeField]
		public BattleAssistanceTargetView BattleAssistanceView { get; private set; }

		public void SetState(CameraState state)
		{
		}

		public void PlayNotWorkingAnimation()
		{
		}

		public void SetNotWorkingInstantly()
		{
		}

		public void SetWorking()
		{
		}
	}
}
