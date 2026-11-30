using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class AvatarHumanBoneExtraData : IRiggingBoneExtraData
	{
		[SerializeField]
		public int avatarHumanBoneIndex;

		[SerializeField]
		public Vector3 Min;

		[SerializeField]
		public Vector3 Max;

		[SerializeField]
		public Vector3 Center;

		[SerializeField]
		public float AxisLength;

		[SerializeField]
		public bool UseDefaultValues;

		internal AvatarHumanBoneExtraData Clone()
		{
			return null;
		}

		internal void GetAvatarData(HumanBone humanBone)
		{
		}
	}
}
