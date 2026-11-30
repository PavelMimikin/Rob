using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "PositionAnimation", menuName = "ScriptableObjects/IK/Animation_Position")]
	public class PositionAnimationProperty : TransformAnimationPropertyNode<PositionKey>
	{
		internal override void Process(AnimationPlayQueue queue, float normalizedTime)
		{
		}
	}
}
