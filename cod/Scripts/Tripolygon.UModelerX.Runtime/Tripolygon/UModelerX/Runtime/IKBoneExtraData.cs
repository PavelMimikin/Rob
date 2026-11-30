using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class IKBoneExtraData : IRiggingBoneExtraData
	{
		[SerializeField]
		public bool isIKTarget;

		public Vector3 polePosition;

		public bool IsIKTarget
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Vector3 PolePosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
			set
			{
			}
		}

		public void Init(List<RiggingBoneTree.RiggingBone> riggingBones, RiggingBoneTree.RiggingBone riggingBone)
		{
		}

		internal IKBoneExtraData Clone()
		{
			return null;
		}
	}
}
