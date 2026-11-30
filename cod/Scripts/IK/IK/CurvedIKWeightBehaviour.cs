using UnityEngine;

namespace IK
{
	public class CurvedIKWeightBehaviour : IKWeightBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		private string _motionTimeParameter;

		[SerializeField]
		private AnimationCurve _weight;

		private int _parameterHash;

		protected override float GetWeight(Animator animator, float normalizedTime)
		{
			return 0f;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
