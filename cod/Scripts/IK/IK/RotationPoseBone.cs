using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "RotationPoseBone", menuName = "ScriptableObjects/IK/RotationPose")]
	public class RotationPoseBone : PoseBoneSerialized<RotationPoseData>
	{
		protected override void EnsureQuaternionContinuity(ref RotationPoseData data)
		{
		}
	}
}
