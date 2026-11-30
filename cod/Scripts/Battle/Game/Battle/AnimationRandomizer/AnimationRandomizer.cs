using UnityEngine;

namespace Game.Battle.AnimationRandomizer
{
	public class AnimationRandomizer : StateMachineBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AnimationRandomizerSettings _randomizerSettings;

		[SerializeField]
		private string _indexParameterName;

		private int _indexHash;

		private float _oldNt;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		private void SetNewIndex(Animator animator)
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
