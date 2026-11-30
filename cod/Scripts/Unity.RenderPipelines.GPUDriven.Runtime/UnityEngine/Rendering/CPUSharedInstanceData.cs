using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	internal struct CPUSharedInstanceData : IDisposable
	{
		[IsReadOnly]
		internal struct ReadOnly
		{
			public readonly ReadOnly<int> instanceIndices;

			public readonly ReadOnly<SharedInstanceHandle> instances;

			public readonly ReadOnly<EntityId> rendererGroupIDs;

			public readonly ReadOnly<SmallEntityIdArray> materialIDArrays;

			public readonly ReadOnly<EntityId> meshIDs;

			public readonly ReadOnly<AABB> localAABBs;

			public readonly ReadOnly<CPUSharedInstanceFlags> flags;

			public readonly ReadOnly<uint> lodGroupAndMasks;

			public readonly ReadOnly<GPUDrivenMeshLodInfo> meshLodInfos;

			public readonly ReadOnly<int> gameObjectLayers;

			public readonly ReadOnly<int> refCounts;

			public int handlesLength
			{
				get
				{
					return 0;
				}
			}

			public int instancesLength
			{
				get
				{
					return 0;
				}
			}

			public ReadOnly([In][IsReadOnly] ref CPUSharedInstanceData instanceData)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_0087: Unknown result type (might be due to invalid IL or missing references)
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0095: Unknown result type (might be due to invalid IL or missing references)
				//IL_0097: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
				instanceIndices = default(ReadOnly<int>);
				instances = default(ReadOnly<SharedInstanceHandle>);
				rendererGroupIDs = default(ReadOnly<EntityId>);
				materialIDArrays = default(ReadOnly<SmallEntityIdArray>);
				meshIDs = default(ReadOnly<EntityId>);
				localAABBs = default(ReadOnly<AABB>);
				flags = default(ReadOnly<CPUSharedInstanceFlags>);
				lodGroupAndMasks = default(ReadOnly<uint>);
				meshLodInfos = default(ReadOnly<GPUDrivenMeshLodInfo>);
				gameObjectLayers = default(ReadOnly<int>);
				refCounts = default(ReadOnly<int>);
			}

			public int SharedInstanceToIndex(SharedInstanceHandle instance)
			{
				return 0;
			}

			public SharedInstanceHandle IndexToSharedInstance(int index)
			{
				return default(SharedInstanceHandle);
			}

			public bool IsValidSharedInstance(SharedInstanceHandle instance)
			{
				return false;
			}

			public bool IsValidIndex(int index)
			{
				return false;
			}

			public int InstanceToIndex([In][IsReadOnly] ref CPUInstanceData.ReadOnly instanceData, InstanceHandle instance)
			{
				return 0;
			}
		}

		private const int k_InvalidIndex = -1;

		private const uint k_InvalidLODGroupAndMask = uint.MaxValue;

		private NativeArray<int> m_StructData;

		private NativeList<int> m_InstanceIndices;

		public NativeArray<SharedInstanceHandle> instances;

		public NativeArray<EntityId> rendererGroupIDs;

		public NativeArray<SmallEntityIdArray> materialIDArrays;

		public NativeArray<EntityId> meshIDs;

		public NativeArray<AABB> localAABBs;

		public NativeArray<CPUSharedInstanceFlags> flags;

		public NativeArray<uint> lodGroupAndMasks;

		public NativeArray<GPUDrivenMeshLodInfo> meshLodInfos;

		public NativeArray<int> gameObjectLayers;

		public NativeArray<int> refCounts;

		public int instancesLength
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int instancesCapacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int handlesLength
		{
			get
			{
				return 0;
			}
		}

		public void Initialize(int initCapacity)
		{
		}

		public void Dispose()
		{
		}

		private void Grow(int newCapacity)
		{
		}

		private void AddUnsafe(SharedInstanceHandle instance)
		{
		}

		public int SharedInstanceToIndex(SharedInstanceHandle instance)
		{
			return 0;
		}

		public SharedInstanceHandle IndexToSharedInstance(int index)
		{
			return default(SharedInstanceHandle);
		}

		public int InstanceToIndex([In][IsReadOnly] ref CPUInstanceData instanceData, InstanceHandle instance)
		{
			return 0;
		}

		public bool IsValidInstance(SharedInstanceHandle instance)
		{
			return false;
		}

		public bool IsFreeInstanceHandle(SharedInstanceHandle instance)
		{
			return false;
		}

		public bool IsValidIndex(int index)
		{
			return false;
		}

		public int GetFreeInstancesCount()
		{
			return 0;
		}

		public void EnsureFreeInstances(int instancesCount)
		{
		}

		public void AddNoGrow(SharedInstanceHandle instance)
		{
		}

		public void Add(SharedInstanceHandle instance)
		{
		}

		public void Remove(SharedInstanceHandle instance)
		{
		}

		public int Get_RendererGroupID(SharedInstanceHandle instance)
		{
			return 0;
		}

		public int Get_MeshID(SharedInstanceHandle instance)
		{
			return 0;
		}

		public ref AABB Get_LocalAABB(SharedInstanceHandle instance)
		{
			throw null;
		}

		public CPUSharedInstanceFlags Get_Flags(SharedInstanceHandle instance)
		{
			return default(CPUSharedInstanceFlags);
		}

		public uint Get_LODGroupAndMask(SharedInstanceHandle instance)
		{
			return 0u;
		}

		public int Get_GameObjectLayer(SharedInstanceHandle instance)
		{
			return 0;
		}

		public int Get_RefCount(SharedInstanceHandle instance)
		{
			return 0;
		}

		public ref SmallEntityIdArray Get_MaterialIDs(SharedInstanceHandle instance)
		{
			throw null;
		}

		public void Set_RendererGroupID(SharedInstanceHandle instance, int rendererGroupID)
		{
		}

		public void Set_MeshID(SharedInstanceHandle instance, int meshID)
		{
		}

		public void Set_LocalAABB(SharedInstanceHandle instance, [In][IsReadOnly] ref AABB localAABB)
		{
		}

		public void Set_Flags(SharedInstanceHandle instance, CPUSharedInstanceFlags instanceFlags)
		{
		}

		public void Set_LODGroupAndMask(SharedInstanceHandle instance, uint lodGroupAndMask)
		{
		}

		public void Set_GameObjectLayer(SharedInstanceHandle instance, int gameObjectLayer)
		{
		}

		public void Set_RefCount(SharedInstanceHandle instance, int refCount)
		{
		}

		public void Set_MaterialIDs(SharedInstanceHandle instance, [In][IsReadOnly] ref SmallEntityIdArray materialIDs)
		{
		}

		public void Set(SharedInstanceHandle instance, EntityId rendererGroupID, [In][IsReadOnly] ref SmallEntityIdArray materialIDs, int meshID, [In][IsReadOnly] ref AABB localAABB, TransformUpdateFlags transformUpdateFlags, InstanceFlags instanceFlags, uint lodGroupAndMask, GPUDrivenMeshLodInfo meshLodInfo, int gameObjectLayer, int refCount)
		{
		}

		public void SetDefault(SharedInstanceHandle instance)
		{
		}

		public ReadOnly AsReadOnly()
		{
			return default(ReadOnly);
		}
	}
}
