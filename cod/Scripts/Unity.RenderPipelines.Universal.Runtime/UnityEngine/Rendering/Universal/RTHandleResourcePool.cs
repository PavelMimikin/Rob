using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	internal class RTHandleResourcePool
	{
		[TupleElementNames(new string[] { "resource", "frameIndex" })]
		protected Dictionary<int, SortedList<int, ValueTuple<RTHandle, int>>> m_ResourcePool;

		protected List<int> m_RemoveList;

		protected static int s_CurrentStaleResourceCount;

		protected static int s_StaleResourceLifetime;

		protected static int s_StaleResourceMaxCapacity;

		internal int staleResourceCapacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		internal bool AddResourceToPool([In][IsReadOnly] ref TextureDesc texDesc, RTHandle resource, int currentFrameIndex)
		{
			return false;
		}

		internal bool TryGetResource([In][IsReadOnly] ref TextureDesc texDesc, out RTHandle resource, bool usepool = true)
		{
			resource = null;
			return false;
		}

		internal void Cleanup()
		{
		}

		protected static bool ShouldReleaseResource(int lastUsedFrameIndex, int currentFrameIndex)
		{
			return false;
		}

		internal void PurgeUnusedResources(int currentFrameIndex)
		{
		}

		internal void LogDebugInfo()
		{
		}

		internal int GetHashCodeWithNameHash([In][IsReadOnly] ref TextureDesc texDesc)
		{
			return 0;
		}

		internal static TextureDesc CreateTextureDesc(RenderTextureDescriptor desc, TextureSizeMode textureSizeMode = TextureSizeMode.Explicit, int anisoLevel = 1, float mipMapBias = 0f, FilterMode filterMode = (FilterMode)0, TextureWrapMode wrapMode = (TextureWrapMode)1, string name = "")
		{
			return default(TextureDesc);
		}
	}
}
