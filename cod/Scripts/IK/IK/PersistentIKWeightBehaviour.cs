using UnityEngine;

namespace IK
{
	public class PersistentIKWeightBehaviour : IKWeightBehaviour
	{
		[SerializeField]
		private int _weight;

		protected override float GetWeight(Animator animator, float normalizedTime)
		{
			return 0f;
		}
	}
}
