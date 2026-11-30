using UnityEngine;

namespace IK
{
	public class BlendTreeIKWeightBehavior : IKWeightBehaviour
	{
		[SerializeField]
		private TreeWeightSource _source;

		protected override float GetWeight(Animator animator, float normalizedTime)
		{
			return 0f;
		}
	}
}
