using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	internal class LODGroupDataPool : IDisposable
	{
		private static class LodGroupShaderIDs
		{
			public static readonly int _SupportDitheringCrossFade;

			public static readonly int _LodGroupCullingDataGPUByteSize;

			public static readonly int _LodGroupCullingDataStartOffset;

			public static readonly int _LodCullingDataQueueCount;

			public static readonly int _InputLodCullingDataIndices;

			public static readonly int _InputLodCullingDataBuffer;

			public static readonly int _LodGroupCullingData;
		}

		private NativeList<LODGroupData> m_LODGroupData;

		private NativeParallelHashMap<int, GPUInstanceIndex> m_LODGroupDataHash;

		private NativeList<LODGroupCullingData> m_LODGroupCullingData;

		private NativeList<GPUInstanceIndex> m_FreeLODGroupDataHandles;

		private int m_CrossfadedRendererCount;

		private bool m_SupportDitheringCrossFade;

		public NativeParallelHashMap<int, GPUInstanceIndex> lodGroupDataHash
		{
			get
			{
				return default(NativeParallelHashMap<int, GPUInstanceIndex>);
			}
		}

		public NativeList<LODGroupCullingData> lodGroupCullingData
		{
			get
			{
				return default(NativeList<LODGroupCullingData>);
			}
		}

		public int crossfadedRendererCount
		{
			get
			{
				return 0;
			}
		}

		public int activeLodGroupCount
		{
			get
			{
				return 0;
			}
		}

		public LODGroupDataPool(GPUResidentDrawerResources resources, int initialInstanceCount, bool supportDitheringCrossFade)
		{
		}

		public void Dispose()
		{
		}

		public void UpdateLODGroupTransformData([In][IsReadOnly] ref GPUDrivenLODGroupData inputData)
		{
		}

		public void UpdateLODGroupData([In][IsReadOnly] ref GPUDrivenLODGroupData inputData)
		{
		}

		public void FreeLODGroupData(NativeArray<EntityId> destroyedLODGroupsID)
		{
		}
	}
}
