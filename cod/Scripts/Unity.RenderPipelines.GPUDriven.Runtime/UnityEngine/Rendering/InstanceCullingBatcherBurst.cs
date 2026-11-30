using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOT;
using Unity.Burst;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	[BurstCompile]
	internal static class InstanceCullingBatcherBurst
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal delegate void RemoveDrawInstanceIndices_00000188_0024PostfixBurstDelegate([In][IsReadOnly] ref NativeArray<int> drawInstanceIndices, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches);

		internal static class RemoveDrawInstanceIndices_00000188_0024BurstDirectCall
		{
			private static IntPtr Pointer;

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
			}

			private static IntPtr GetFunctionPointer()
			{
				return (IntPtr)0;
			}

			public static void Invoke([In][IsReadOnly] ref NativeArray<int> drawInstanceIndices, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches)
			{
			}
		}

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		internal delegate void CreateDrawBatches_0000018C_0024PostfixBurstDelegate(bool implicitInstanceIndices, [In][IsReadOnly] ref NativeArray<InstanceHandle> instances, [In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMeshID> batchMeshHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances);

		internal static class CreateDrawBatches_0000018C_0024BurstDirectCall
		{
			private static IntPtr Pointer;

			[BurstDiscard]
			private static void GetFunctionPointerDiscard(ref IntPtr P_0)
			{
			}

			private static IntPtr GetFunctionPointer()
			{
				return (IntPtr)0;
			}

			public static void Invoke(bool implicitInstanceIndices, [In][IsReadOnly] ref NativeArray<InstanceHandle> instances, [In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMeshID> batchMeshHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances)
			{
			}
		}

		private static void RemoveDrawRange([In][IsReadOnly] ref RangeKey key, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges)
		{
		}

		private static void RemoveDrawBatch([In][IsReadOnly] ref DrawKey key, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches)
		{
		}

		[BurstCompile(DisableSafetyChecks = true, OptimizeFor = OptimizeFor.Performance)]
		[MonoPInvokeCallback(typeof(UnityEngine_002ERendering_002ERemoveDrawInstanceIndices_00000188_0024PostfixBurstDelegate))]
		public static void RemoveDrawInstanceIndices([In][IsReadOnly] ref NativeArray<int> drawInstanceIndices, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches)
		{
		}

		private static ref DrawRange EditDrawRange([In][IsReadOnly] ref RangeKey key, NativeParallelHashMap<RangeKey, int> rangeHash, NativeList<DrawRange> drawRanges)
		{
			throw null;
		}

		private static ref DrawBatch EditDrawBatch([In][IsReadOnly] ref DrawKey key, [In][IsReadOnly] ref SubMeshDescriptor subMeshDescriptor, NativeParallelHashMap<DrawKey, int> batchHash, NativeList<DrawBatch> drawBatches)
		{
			throw null;
		}

		private static void ProcessRenderer(int i, bool implicitInstanceIndices, [In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, NativeParallelHashMap<EntityId, BatchMeshID> batchMeshHash, NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialDataHash, NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash, NativeArray<InstanceHandle> instances, NativeList<DrawInstance> drawInstances, NativeParallelHashMap<RangeKey, int> rangeHash, NativeList<DrawRange> drawRanges, NativeParallelHashMap<DrawKey, int> batchHash, NativeList<DrawBatch> drawBatches)
		{
		}

		[BurstCompile(DisableSafetyChecks = true, OptimizeFor = OptimizeFor.Performance)]
		[MonoPInvokeCallback(typeof(UnityEngine_002ERendering_002ECreateDrawBatches_0000018C_0024PostfixBurstDelegate))]
		public static void CreateDrawBatches(bool implicitInstanceIndices, [In][IsReadOnly] ref NativeArray<InstanceHandle> instances, [In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMeshID> batchMeshHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[BurstCompile(DisableSafetyChecks = true, OptimizeFor = OptimizeFor.Performance)]
		internal static void RemoveDrawInstanceIndices_0024BurstManaged([In][IsReadOnly] ref NativeArray<int> drawInstanceIndices, ref NativeList<DrawInstance> drawInstances, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawRange> drawRanges, ref NativeList<DrawBatch> drawBatches)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[BurstCompile(DisableSafetyChecks = true, OptimizeFor = OptimizeFor.Performance)]
		internal static void CreateDrawBatches_0024BurstManaged(bool implicitInstanceIndices, [In][IsReadOnly] ref NativeArray<InstanceHandle> instances, [In][IsReadOnly] ref GPUDrivenRendererGroupData rendererData, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMeshID> batchMeshHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, BatchMaterialID> batchMaterialHash, [In][IsReadOnly] ref NativeParallelHashMap<EntityId, GPUDrivenPackedMaterialData> packedMaterialDataHash, ref NativeParallelHashMap<RangeKey, int> rangeHash, ref NativeList<DrawRange> drawRanges, ref NativeParallelHashMap<DrawKey, int> batchHash, ref NativeList<DrawBatch> drawBatches, ref NativeList<DrawInstance> drawInstances)
		{
		}
	}
}
