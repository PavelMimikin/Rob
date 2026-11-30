using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using Utils.Builder.Content.Water.Scripts.QuadTree.Jobs;
using Utils.Geometry;

namespace Utils.Builder.Content.Water.Scripts.QuadTree
{
	public class WaterQuadTreeRenderer : IDisposable
	{
		private const string _waterShadingPassName = "WaterShading";

		private const string _waterDepthOnlyPassName = "WaterDepthOnly";

		private readonly WaterQuadTreeSettings _settings;

		private readonly WaterQuadTreeMeshes _meshes;

		private Material _waterMaterial;

		private Material _waterLodMaterial;

		private Material _depthMaterial;

		private Material _depthLodMaterial;

		private readonly Dictionary<byte, List<WaterQuadTreeRenderBatch>> _batches;

		private readonly CameraPlanes _cameraPlanes;

		private NativeArray<int> _quadTreeRootNodesIds;

		private NativeArray<WaterQuadTreeNode> _quadTreeNodes;

		private NativeArray<float> _nodeSwitchSquareDistances;

		private NativeArray<Vector3> _nodeScales;

		private NativeList<WaterQuadTreeNodeRenderData> _renderData;

		private JobHandle _jobHandle;

		private Camera _camera;

		private bool _batchesPrepared;

		public WaterQuadTreeRenderer(WaterQuadTreeData data, WaterQuadTreeSettings settings, WaterQuadTreeMeshes meshes, Material waterMaterial, Material waterLodMaterial)
		{
		}

		public void Update(WaterQuadTreeQualitySettings quadTreeQualitySettings, int maxDeepness)
		{
		}

		public void Draw()
		{
		}

		private void CreateMaterialInstances(Material waterMaterial, Material waterLodMaterial)
		{
		}

		private void DestroyMaterialInstances()
		{
		}

		public void Dispose()
		{
		}
	}
}
