using System;
using UnityEngine;

namespace IK
{
	[Serializable]
	public struct RotationPoseData
	{
		[SerializeField]
		public Quaternion Rotation;

		[SerializeField]
		[Range(0f, 1f)]
		public float Weight;
	}
}
