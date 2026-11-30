using System;
using UnityEngine;

namespace Utils.InstancedRendering.Indirect
{
	[Serializable]
	public struct InstancedIndirectPackedMatrix
	{
		public float C0X;

		public float C0Y;

		public float C0Z;

		public float C1X;

		public float C1Y;

		public float C1Z;

		public float C2X;

		public float C2Y;

		public float C2Z;

		public float C3X;

		public float C3Y;

		public float C3Z;

		public InstancedIndirectPackedMatrix(Matrix4x4 m)
		{
			C0X = 0f;
			C0Y = 0f;
			C0Z = 0f;
			C1X = 0f;
			C1Y = 0f;
			C1Z = 0f;
			C2X = 0f;
			C2Y = 0f;
			C2Z = 0f;
			C3X = 0f;
			C3Y = 0f;
			C3Z = 0f;
		}
	}
}
