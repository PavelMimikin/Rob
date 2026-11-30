using UnityEngine;

namespace IK
{
	public class ParameterIKWeightBehavior : IKWeightBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		private string _weightParameter;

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
