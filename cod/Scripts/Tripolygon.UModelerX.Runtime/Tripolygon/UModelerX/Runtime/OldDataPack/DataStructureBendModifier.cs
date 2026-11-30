using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureBendModifier : DataStructureOperatorModifier
	{
		public enum EBendAxis
		{
			X = 0,
			Y = 1,
			Z = 2
		}

		[Serializable]
		public struct Properties
		{
			public float Angle;

			public float Direction;

			public EBendAxis BendAxis;

			public bool LimitEffect;

			public float UpperLimit;

			public float LowerLimit;

			public Vector3 Pivot;
		}

		public Properties properties;

		public override void Deserialize(UMXModifier modifier)
		{
		}
	}
}
