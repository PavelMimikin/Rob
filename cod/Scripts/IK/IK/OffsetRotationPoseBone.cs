using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "OffsetRotationPoseBone", menuName = "ScriptableObjects/IK/OffsetRotationPose")]
	public class OffsetRotationPoseBone : PoseBoneSerialized<OffsetRotationData>
	{
		protected override void EnsureQuaternionContinuity(ref OffsetRotationData data)
		{
		}
	}
}
