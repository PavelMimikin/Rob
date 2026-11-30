using System;
using System.Collections.Generic;
using Game.Battle.Entities.Shared;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter
{
	public class StateEventBehavior : StateMachineBehaviour
	{
		[Serializable]
		private struct CustomEvent
		{
			public AnimatorId.Event Event;

			public float NormalizedTime;
		}

		[SerializeField]
		private AnimatorId.State _state;

		[SerializeField]
		private bool _registerStateOnlyIfWeightGreaterThanZero;

		[SerializeField]
		private List<CustomEvent> _customEvents;

		[SerializeField]
		private string _motionTime;

		private AnimationStateAssistant _assistant;

		private bool _isInited;

		private bool _isEntered;

		private float _lastUpdateNT;

		private int _motionTimeParam;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private float GetNormalizedTime(Animator animator, AnimatorStateInfo stateInfo)
		{
			return 0f;
		}

		private void Initialize(Animator animator)
		{
		}
	}
}
