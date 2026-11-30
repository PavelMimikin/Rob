using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class EnvelopeBoneExtraData : IRiggingBoneExtraData
	{
		[SerializeField]
		public bool IsEnable;

		[SerializeField]
		public Vector3 startPosition;

		[SerializeField]
		public Vector3 endPosition;

		[SerializeField]
		public float startRadius;

		[SerializeField]
		public float endRadius;

		[SerializeField]
		public float startInnerRadius;

		[SerializeField]
		public float endInnerRadius;

		public float StartRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float EndRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float StartInnerRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float EndInnerRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void Init(List<RiggingBoneTree.RiggingBone> riggingBones, RiggingBoneTree.RiggingBone riggingBone)
		{
		}

		internal EnvelopeBoneExtraData Clone()
		{
			return null;
		}
	}
}
