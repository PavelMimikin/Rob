using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	internal struct CPUInstanceData : IDisposable
	{
		[IsReadOnly]
		internal struct ReadOnly
		{
			public readonly ReadOnly<int> instanceIndices;

			public readonly ReadOnly<InstanceHandle> instances;

			public readonly ReadOnly<SharedInstanceHandle> sharedInstances;

			public readonly ParallelBitArray localToWorldIsFlippedBits;

			public readonly ReadOnly<AABB> worldAABBs;

			public readonly ReadOnly<int> tetrahedronCacheIndices;

			public readonly ParallelBitArray movedInCurrentFrameBits;

			public readonly ParallelBitArray movedInPreviousFrameBits;

			public readonly ParallelBitArray visibleInPreviousFrameBits;

			public readonly EditorInstanceDataArrays.ReadOnly editorData;

			public readonly ReadOnly<GPUDrivenRendererMeshLodData> meshLodData;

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

			public ReadOnly([In][IsReadOnly] ref CPUInstanceData instanceData)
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
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_0047: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
				instanceIndices = default(ReadOnly<int>);
				instances = default(ReadOnly<InstanceHandle>);
				sharedInstances = default(ReadOnly<SharedInstanceHandle>);
				localToWorldIsFlippedBits = default(ParallelBitArray);
				worldAABBs = default(ReadOnly<AABB>);
				tetrahedronCacheIndices = default(ReadOnly<int>);
				movedInCurrentFrameBits = default(ParallelBitArray);
				movedInPreviousFrameBits = default(ParallelBitArray);
				visibleInPreviousFrameBits = default(ParallelBitArray);
				editorData = default(EditorInstanceDataArrays.ReadOnly);
				meshLodData = default(ReadOnly<GPUDrivenRendererMeshLodData>);
			}

			public int InstanceToIndex(InstanceHandle instance)
			{
				return 0;
			}

			public InstanceHandle IndexToInstance(int index)
			{
				return default(InstanceHandle);
			}

			public bool IsValidInstance(InstanceHandle instance)
			{
				return false;
			}

			public bool IsValidIndex(int index)
			{
				return false;
			}
		}

		private const int k_InvalidIndex = -1;

		private NativeArray<int> m_StructData;

		private NativeList<int> m_InstanceIndices;

		public NativeArray<InstanceHandle> instances;

		public NativeArray<SharedInstanceHandle> sharedInstances;

		public ParallelBitArray localToWorldIsFlippedBits;

		public NativeArray<AABB> worldAABBs;

		public NativeArray<int> tetrahedronCacheIndices;

		public ParallelBitArray movedInCurrentFrameBits;

		public ParallelBitArray movedInPreviousFrameBits;

		public ParallelBitArray visibleInPreviousFrameBits;

		public EditorInstanceDataArrays editorData;

		public NativeArray<GPUDrivenRendererMeshLodData> meshLodData;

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

		private void AddUnsafe(InstanceHandle instance)
		{
		}

		public int InstanceToIndex(InstanceHandle instance)
		{
			return 0;
		}

		public InstanceHandle IndexToInstance(int index)
		{
			return default(InstanceHandle);
		}

		public bool IsValidInstance(InstanceHandle instance)
		{
			return false;
		}

		public bool IsFreeInstanceHandle(InstanceHandle instance)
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

		public void AddNoGrow(InstanceHandle instance)
		{
		}

		public void Add(InstanceHandle instance)
		{
		}

		public void Remove(InstanceHandle instance)
		{
		}

		public void Set(InstanceHandle instance, SharedInstanceHandle sharedInstance, bool localToWorldIsFlipped, [In][IsReadOnly] ref AABB worldAABB, int tetrahedronCacheIndex, bool movedInCurrentFrame, bool movedInPreviousFrame, bool visibleInPreviousFrame, [In][IsReadOnly] ref GPUDrivenRendererMeshLodData meshLod)
		{
		}

		public void SetDefault(InstanceHandle instance)
		{
		}

		public SharedInstanceHandle Get_SharedInstance(InstanceHandle instance)
		{
			return default(SharedInstanceHandle);
		}

		public bool Get_LocalToWorldIsFlipped(InstanceHandle instance)
		{
			return false;
		}

		public AABB Get_WorldAABB(InstanceHandle instance)
		{
			return default(AABB);
		}

		public int Get_TetrahedronCacheIndex(InstanceHandle instance)
		{
			return 0;
		}

		public ref AABB Get_WorldBounds(InstanceHandle instance)
		{
			throw null;
		}

		public bool Get_MovedInCurrentFrame(InstanceHandle instance)
		{
			return false;
		}

		public bool Get_MovedInPreviousFrame(InstanceHandle instance)
		{
			return false;
		}

		public bool Get_VisibleInPreviousFrame(InstanceHandle instance)
		{
			return false;
		}

		public GPUDrivenRendererMeshLodData Get_MeshLodData(InstanceHandle instance)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(GPUDrivenRendererMeshLodData);
		}

		public void Set_SharedInstance(InstanceHandle instance, SharedInstanceHandle sharedInstance)
		{
		}

		public void Set_LocalToWorldIsFlipped(InstanceHandle instance, bool isFlipped)
		{
		}

		public void Set_WorldAABB(InstanceHandle instance, [In][IsReadOnly] ref AABB worldBounds)
		{
		}

		public void Set_TetrahedronCacheIndex(InstanceHandle instance, int tetrahedronCacheIndex)
		{
		}

		public void Set_MovedInCurrentFrame(InstanceHandle instance, bool movedInCurrentFrame)
		{
		}

		public void Set_MovedInPreviousFrame(InstanceHandle instance, bool movedInPreviousFrame)
		{
		}

		public void Set_VisibleInPreviousFrame(InstanceHandle instance, bool visibleInPreviousFrame)
		{
		}

		public void Set_MeshLodData(InstanceHandle instance, GPUDrivenRendererMeshLodData meshLod)
		{
		}

		public ReadOnly AsReadOnly()
		{
			return default(ReadOnly);
		}
	}
}
