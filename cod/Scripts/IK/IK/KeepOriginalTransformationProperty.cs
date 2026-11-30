using UnityEngine;

namespace IK
{
	public class KeepOriginalTransformationProperty : AnimationProperty
	{
		[SerializeField]
		private TransformReference _transformReference;

		internal override void Process(AnimationPlayQueue queue, float normalizedTime)
		{
		}

		internal override void UpdateResourcesInUse(AnimationPlayQueue queue)
		{
		}
	}
}
