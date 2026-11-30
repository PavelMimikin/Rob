using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "LocalRotationPoseBone_Blend", menuName = "ScriptableObjects/IK/Target2/LocalRotationPose_Blend")]
	public class LocalRotationBlendPose2D : BlendPose2D<Quaternion>
	{
		protected override Quaternion Multiply(Quaternion data, float multiplier)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}

		protected override Quaternion Sum(Quaternion x, Quaternion y)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Quaternion);
		}
	}
}
