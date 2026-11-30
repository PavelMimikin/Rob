using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "RotationAnimation", menuName = "ScriptableObjects/IK/Animation_Rotation")]
	public class RotationAnimationProperty : TransformAnimationPropertyNode<RotationKey>
	{
		private void OnValidate()
		{
		}

		internal override void Process(AnimationPlayQueue queue, float normalizedTime)
		{
		}
	}
}
