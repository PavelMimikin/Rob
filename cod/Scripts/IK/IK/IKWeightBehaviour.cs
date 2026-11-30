using UnityEngine;

namespace IK
{
	public abstract class IKWeightBehaviour : StateMachineBehaviour
	{
		private static int Empty;

		[SerializeField]
		private TargetIK _layer;

		private ISetIKWeight _ikWeightManager;

		private bool _isInited;

		protected abstract float GetWeight(Animator animator, float normalizedTime);

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}
	}
}
