using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "RotationPoseBone", menuName = "ScriptableObjects/IK/LocalRotationPose")]
	public class LocalRotationPoseBone : PoseBoneSerialized<Quaternion>
	{
		protected override void EnsureQuaternionContinuity(ref Quaternion data)
		{
		}
	}
}
