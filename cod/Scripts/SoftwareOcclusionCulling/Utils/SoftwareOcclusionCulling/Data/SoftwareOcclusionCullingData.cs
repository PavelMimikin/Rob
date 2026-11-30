using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Utils.Geometry;

namespace Utils.SoftwareOcclusionCulling.Data
{
	[Serializable]
	public class SoftwareOcclusionCullingData
	{
		public float3[] MeshOccluderVertices;

		public int3[] MeshOccluderIndices;

		public bool[] MeshOccluderIndicesPerformBackFaceCulling;

		public int2[] MeshChunkIndexStartAndCount;

		public Bounds[] MeshChunkBounds;

		public List<OrientedBoundingBoxData> Occludees;

		public List<RendererOccludee> OccludeesRenderers;

		public List<OccludeeScreenSizeCullingMode> OccludeesScreenSizeCullingMode;

		public List<OrientedBoundingBoxData> OccludeesForShadow;

		public Bounds[] OccludeesBoundsForShadow;

		public List<Renderer> SceneParticleSystemsRenderer;

		public Light DirectionalLight;
	}
}
