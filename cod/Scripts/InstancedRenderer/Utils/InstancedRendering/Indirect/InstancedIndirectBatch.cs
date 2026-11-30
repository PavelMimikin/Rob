using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;
using Utils.InstancedRendering.Data;
using Utils.InstancedRendering.SharedJobs;

namespace Utils.InstancedRendering.Indirect
{
	public class InstancedIndirectBatch
	{
		private static readonly int _instanceDrawDataBuffer;

		private static readonly int _propertiesBuffer;

		private static readonly int _instancesOffset;

		private const string _lodFadeCrossFadeKeyword = "LOD_FADE_CROSSFADE";

		private readonly bool _isShadowsEnabled;

		private readonly int _lodCount;

		private readonly Mesh[] _meshes;

		private readonly Material[] _materials;

		private readonly Material[] _depthPrePassMaterials;

		private readonly Material[] _shadowMaterials;

		private readonly IndirectDrawIndexedArgs[][] _argsArray;

		private readonly GraphicsBuffer _instancedMeshPropertiesBuffer;

		private readonly GraphicsBuffer _visibleInstancesBuffer;

		private readonly GraphicsBuffer _shadowVisibleInstancesBuffer;

		private NativeArray<InstanceDrawData> _drawData;

		private NativeArray<InstanceDrawData> _shadowDrawData;

		private readonly Bounds[] _boundsPerLod;

		private readonly GraphicsBuffer[] _argsBuffers;

		private readonly GraphicsBuffer[] _shadowArgsBuffers;

		public readonly int PrototypeId;

		public Material[] Materials
		{
			get
			{
				return null;
			}
		}

		public InstancedIndirectBatch(InstancedPrototype instancedPrototype, NativeArray<InstancedMeshProperties> instancedMeshProperties, int maxInstancesVisibleInRuntime, int prototypeId, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, Shader depthPrePassShader)
		{
		}

		public void ConfigureWriteInstancesJob(bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob)
		{
		}

		public void ConfigureSortFrontToBackJob(bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob)
		{
		}

		public int Draw(Camera camera, NativeArray<Instance> _, NativeArray<int> lodStarts, NativeArray<int> lodCounts, NativeArray<Bounds> lodBounds, uint renderingLayerMask, ShadowCastingMode shadowCastingMode, bool isShadowPass)
		{
			return 0;
		}

		private void DrawLod(Camera camera, int lodIndex, Material material, GraphicsBuffer visibleInstancesBuffer, GraphicsBuffer argsBuffer, Bounds worldBounds, int lodStart, uint renderingLayerMask, ShadowCastingMode shadowCastingMode, int renderQueue)
		{
		}

		private static int GetLodInstancesCount(int lodStart, int lodInstancesCount, NativeArray<InstanceDrawData> drawData)
		{
			return 0;
		}

		private static void SetLodCrossFadeKeyword(Material material, bool isEnabled)
		{
		}

		public void DrawGizmos()
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}
