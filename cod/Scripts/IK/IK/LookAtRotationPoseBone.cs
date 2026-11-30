using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "LookAtRotationPoseBone", menuName = "ScriptableObjects/IK/LookAtRotationPoseBone")]
	public class LookAtRotationPoseBone : PoseBoneSerialized<LookAtRotationData>
	{
		protected override void EnsureQuaternionContinuity(ref LookAtRotationData data)
		{
		}
	}
}
