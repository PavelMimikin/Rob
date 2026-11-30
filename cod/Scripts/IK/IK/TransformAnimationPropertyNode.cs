using UnityEngine;

namespace IK
{
	public abstract class TransformAnimationPropertyNode<T> : AnimationPropertyNode<T>, ISerializationCallbackReceiver where T : AnimationPropertyKey
	{
		[SerializeField]
		private string _transformName;

		public int TransformName { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		internal override void UpdateResourcesInUse(AnimationPlayQueue queue)
		{
		}
	}
}
