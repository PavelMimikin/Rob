using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.InstancedRendering.Data
{
	public class InstancedPrototype
	{
		public readonly List<InstancedPrototypeLodSettings> LodsSettings;

		public readonly List<InstancedPrototypeLod> Lods;

		public readonly float2 VisibleDistance;

		public readonly float LodSwitchOffsetHalfDistance;

		public readonly Bounds Bounds;

		public readonly float4 BoundsRectMinMax;

		public readonly int2[] DistanceToMaxInstancesVisibleInRuntime;

		public InstancedPrototype(List<InstancedPrototypeLodSettings> lodsSettings, List<InstancedPrototypeLod> lods, float2 visibleDistance, float lodSwitchOffsetHalfDistance, Bounds bounds, int2[] distanceToMaxInstancesVisibleInRuntime)
		{
		}
	}
}
