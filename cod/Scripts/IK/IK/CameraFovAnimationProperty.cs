using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "CameraAnimation", menuName = "ScriptableObjects/IK/Animation_Camera")]
	public class CameraFovAnimationProperty : TransformAnimationPropertyNode<CameraFovPropertyKey>
	{
		internal override void Process(AnimationPlayQueue queue, float normalizedTime)
		{
		}

		internal override void UpdateResourcesInUse(AnimationPlayQueue queue)
		{
		}
	}
}
