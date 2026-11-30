using System;
using UnityEngine;

namespace IK
{
	[Serializable]
	public class RotationKey : AnimationPropertyKey
	{
		[SerializeField]
		public Quaternion Rotation;
	}
}
