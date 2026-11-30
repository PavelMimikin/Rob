using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering
{
	internal struct IndirectBufferContextStorage : IDisposable
	{
		private const int kAllocatorCount = 2;

		internal const int kInstanceInfoGpuOffsetMultiplier = 2;

		private IndirectBufferLimits m_BufferLimits;

		private GraphicsBuffer m_InstanceBuffer;

		private GraphicsBuffer m_InstanceInfoBuffer;

		private NativeArray<IndirectInstanceInfo> m_InstanceInfoStaging;

		private GraphicsBuffer m_DispatchArgsBuffer;

		private GraphicsBuffer m_DrawArgsBuffer;

		private GraphicsBuffer m_DrawInfoBuffer;

		private NativeArray<IndirectDrawInfo> m_DrawInfoStaging;

		private int m_ContextAllocCounter;

		private NativeHashMap<int, int> m_ContextIndexFromViewID;

		private NativeList<IndirectBufferContext> m_Contexts;

		private NativeArray<IndirectBufferAllocInfo> m_ContextAllocInfo;

		private NativeArray<int> m_AllocationCounters;

		public GraphicsBuffer instanceBuffer
		{
			get
			{
				return null;
			}
		}

		public GraphicsBuffer instanceInfoBuffer
		{
			get
			{
				return null;
			}
		}

		public GraphicsBuffer dispatchArgsBuffer
		{
			get
			{
				return null;
			}
		}

		public GraphicsBuffer drawArgsBuffer
		{
			get
			{
				return null;
			}
		}

		public GraphicsBuffer drawInfoBuffer
		{
			get
			{
				return null;
			}
		}

		public GraphicsBufferHandle visibleInstanceBufferHandle
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(GraphicsBufferHandle);
			}
		}

		public GraphicsBufferHandle indirectDrawArgsBufferHandle
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(GraphicsBufferHandle);
			}
		}

		public NativeArray<IndirectInstanceInfo> instanceInfoGlobalArray
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<IndirectInstanceInfo>);
			}
		}

		public NativeArray<IndirectDrawInfo> drawInfoGlobalArray
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<IndirectDrawInfo>);
			}
		}

		public NativeArray<int> allocationCounters
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<int>);
			}
		}

		public IndirectBufferContextHandles ImportBuffers(RenderGraph renderGraph)
		{
			return default(IndirectBufferContextHandles);
		}

		public void Init()
		{
		}

		private void AllocateInstanceBuffers(int maxInstanceCount)
		{
		}

		private void FreeInstanceBuffers()
		{
		}

		private void AllocateDrawBuffers(int maxDrawCount)
		{
		}

		private void FreeDrawBuffers()
		{
		}

		public void Dispose()
		{
		}

		private void SyncContexts()
		{
		}

		private void ResetAllocators()
		{
		}

		private void GrowBuffers()
		{
		}

		public void ClearContextsAndGrowBuffers()
		{
		}

		public int TryAllocateContext(int viewID)
		{
			return 0;
		}

		public int TryGetContextIndex(int viewID)
		{
			return 0;
		}

		public NativeArray<IndirectBufferAllocInfo> GetAllocInfoSubArray(int contextIndex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<IndirectBufferAllocInfo>);
		}

		public IndirectBufferAllocInfo GetAllocInfo(int contextIndex)
		{
			return default(IndirectBufferAllocInfo);
		}

		public void CopyFromStaging(CommandBuffer cmd, [In][IsReadOnly] ref IndirectBufferAllocInfo allocInfo)
		{
		}

		public IndirectBufferLimits GetLimits(int contextIndex)
		{
			return default(IndirectBufferLimits);
		}

		public IndirectBufferContext GetBufferContext(int contextIndex)
		{
			return default(IndirectBufferContext);
		}

		public void SetBufferContext(int contextIndex, IndirectBufferContext ctx)
		{
		}
	}
}
