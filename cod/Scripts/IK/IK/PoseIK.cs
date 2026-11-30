using UnityEngine;

namespace IK
{
	[CreateAssetMenu(fileName = "PoseIK", menuName = "ScriptableObjects/IK/Pose")]
	public class PoseIK : ScriptableObject
	{
		[field: SerializeField]
		public PoseBone[] Bones { get; private set; }
	}
}
