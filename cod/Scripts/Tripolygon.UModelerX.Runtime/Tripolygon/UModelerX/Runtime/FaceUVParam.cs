using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct FaceUVParam
	{
		public enum FaceUVParamType
		{
			Box = 0,
			Cylinder = 1,
			Sphere = 2,
			Triplanar = 3,
			Planar = 4
		}

		[SerializeField]
		public FaceUVParamType uvParamType;

		[SerializeField]
		public int uvChannel;

		[SerializeField]
		public Vector2 uvScale;

		[SerializeField]
		public Vector2 uvShift;

		[SerializeField]
		public float uvRotation;

		[SerializeField]
		public float uvFloatParameter1;
	}
}
