using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Utils.LightProbesManager.CustomLightProbes
{
	public class CustomLightProbesData : ScriptableObject
	{
		public OrientedBoundingBoxData OrientedBoundingBoxData;

		public float3[] Vertices;

		public float3[] HullRays;

		public LightAndOcclusionProbeData[] LightAndOcclusionProbeDatas;

		public CustomLightProbesTetrahedron[] Tetrahedrons;

		public int DefaultTetrahedronIndex;
	}
}
