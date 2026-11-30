using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "IKAnimation", menuName = "ScriptableObjects/IK/Animation_IK")]
	public class IKAnimationProperty : AnimationPropertyNode<IKAnimationKey>, ISerializationCallbackReceiver
	{
		[SerializeField]
		private string _target;

		[SerializeField]
		private string _edge;

		[SerializeField]
		private string _mid;

		[SerializeField]
		private string _root;

		public int Target { get; private set; }

		public int Edge { get; private set; }

		public int Mid { get; private set; }

		public int Root { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		internal override void Process(AnimationPlayQueue queue, float normalizedTime)
		{
		}

		internal override void UpdateResourcesInUse(AnimationPlayQueue queue)
		{
		}
	}
}
