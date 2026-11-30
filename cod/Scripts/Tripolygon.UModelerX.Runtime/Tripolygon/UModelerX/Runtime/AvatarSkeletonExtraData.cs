using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class AvatarSkeletonExtraData : IRiggingBoneExtraData
	{
		[SerializeField]
		public UMXTRS avatarSkeletonLocalTRS;

		internal void GetAvatarSkeletonData(SkeletonBone skeletonBone)
		{
		}
	}
}
