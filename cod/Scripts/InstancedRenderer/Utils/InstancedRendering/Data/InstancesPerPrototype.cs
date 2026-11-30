using System;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.InstancedRendering.Data
{
	[Serializable]
	public class InstancesPerPrototype
	{
		[HideInInspector]
		public Vector3[] Positions;

		[HideInInspector]
		public Quaternion[] Rotations;

		[HideInInspector]
		public float[] Scales;

		[HideInInspector]
		public Color32[] Colors;

		public int InstancesCount;

		public int2[] DistanceToMaxInstancesVisibleInRuntime;
	}
}
