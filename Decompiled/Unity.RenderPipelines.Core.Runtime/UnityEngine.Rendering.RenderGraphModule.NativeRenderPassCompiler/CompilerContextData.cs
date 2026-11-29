using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal class CompilerContextData : IDisposable, RenderGraph.ICompiledGraph
{
	public ref struct PassIterator(CompilerContextData ctx)
	{
		private readonly CompilerContextData m_Ctx = null;

		private int m_Index = 0;

		public ref readonly PassData Current
		{
			get
			{
				throw null;
			}
		}

		public bool MoveNext()
		{
			return false;
		}

		public PassIterator GetEnumerator()
		{
			return default;
		}
	}

	public ref struct NativePassIterator(CompilerContextData ctx)
	{
		private readonly CompilerContextData m_Ctx = null;

		private int m_Index = 0;

		public ref readonly NativePassData Current
		{
			get
			{
				throw null;
			}
		}

		public bool MoveNext()
		{
			return false;
		}

		public NativePassIterator GetEnumerator()
		{
			return default;
		}
	}

	public ResourcesData resources;

	public NativeList<PassData> passData;

	public Dictionary<int, GraphicsFence> fences;

	public DynamicArray<Name> passNames;

	public NativeList<PassInputData> inputData;

	public NativeList<PassOutputData> outputData;

	public NativeList<PassFragmentData> fragmentData;

	public NativeList<ResourceHandle> sampledData;

	public NativeList<ResourceHandle> createData;

	public NativeList<ResourceHandle> destroyData;

	public NativeList<PassRandomWriteData> randomAccessResourceData;

	public NativeList<NativePassData> nativePassData;

	public NativeList<SubPassDescriptor> nativeSubPassData;

	private bool m_AreNativeListsAllocated;

	public PassIterator Passes => default;

	public NativePassIterator NativePasses => default;

	private void AllocateNativeDataStructuresIfNeeded(int estimatedNumPasses)
	{
	}

	public void Initialize(RenderGraphResourceRegistry resourceRegistry, int estimatedNumPasses)
	{
	}

	public void Clear()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref ResourceUnversionedData UnversionedResourceData(in ResourceHandle h)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref ResourceVersionedData VersionedResourceData(in ResourceHandle h)
	{
		throw null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ReadOnlySpan<ResourceReaderData> Readers(in ResourceHandle h)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ref ResourceReaderData ResourceReader(in ResourceHandle h, int i)
	{
		throw null;
	}

	public bool TryAddToFragmentList(in TextureAccess access, int listFirstIndex, int numItems, out string errorMessage)
	{
		errorMessage = null;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Name GetFullPassName(int passId)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetPassName(int passId)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetResourceName(in ResourceHandle h)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetResourceVersionedName(in ResourceHandle h)
	{
		return null;
	}

	public bool TryAddToRandomAccessResourceList(in ResourceHandle h, int randomWriteSlotIndex, bool preserveCounterValue, int listFirstIndex, int numItems, out string errorMessage)
	{
		errorMessage = null;
		return false;
	}

	public void TagAllPasses(int value)
	{
	}

	public void CullAllPasses(bool isCulled)
	{
	}

	public TextureUVOrigin GetTextureUVOrigin(in TextureHandle targetHandle)
	{
		return TextureUVOrigin.BottomLeft;
	}

	internal List<PassData> GetPasses()
	{
		return null;
	}

	internal List<NativePassData> GetNativePasses()
	{
		return null;
	}

	~CompilerContextData()
	{
	}

	public void Dispose()
	{
	}

	private void Cleanup()
	{
	}
}
