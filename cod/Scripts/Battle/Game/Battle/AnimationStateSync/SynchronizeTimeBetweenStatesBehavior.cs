using System.Diagnostics;
using UnityEngine;

namespace Game.Battle.AnimationStateSync
{
	public class SynchronizeTimeBetweenStatesBehavior : StateMachineBehaviour, ISerializationCallbackReceiver
	{
		private enum InitializeState
		{
			NotInited = 0,
			InitFailed = 1,
			InitSuccess = 2
		}

		private enum Endpoint
		{
			Sender = 0,
			Receiver = 1
		}

		[SerializeField]
		private AnimationStateSyncSender.Layer _layer;

		[SerializeField]
		private Endpoint _endpoint;

		[SerializeField]
		private string _speedMultiplierParam;

		[SerializeField]
		[Range(0f, 1f)]
		private float _speedCoeff;

		private AnimationStateSyncSender _sender;

		private AnimationStateSyncReceiver _receiver;

		private InitializeState _state;

		private int _mult;

		private void TryInit(Animator animator)
		{
		}

		[Conditional("DEBUG")]
		private void LogFailSender(Animator animator)
		{
		}

		[Conditional("DEBUG")]
		private void LogFailReceiver(Animator animator)
		{
		}

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
