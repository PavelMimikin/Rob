using System;
using UnityEngine;

namespace IK
{
	[Serializable]
	public struct OffsetRotationData
	{
		public enum OffsetMode
		{
			TakeFromTargetTransform = 0,
			TakeFromAppliedTransform = 1,
			TakeFromRootTransform = 2
		}

		[SerializeField]
		[Range(0f, 1f)]
		public float Weight;

		[SerializeField]
		public Quaternion RotationOffset;

		[SerializeField]
		public OffsetMode Mode;
	}
}
