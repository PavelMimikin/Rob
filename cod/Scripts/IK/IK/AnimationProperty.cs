using UnityEngine;

namespace IK
{
	public abstract class AnimationProperty : ScriptableObject
	{
		[SerializeField]
		public VisibleDistance Distance;

		internal abstract void Process(AnimationPlayQueue queue, float normalizedTime);

		internal abstract void UpdateResourcesInUse(AnimationPlayQueue queue);
	}
}
