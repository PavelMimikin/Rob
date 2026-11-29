using System;
using System.Runtime.CompilerServices;
using Unity.Collections;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal struct NativePassData
{
	public FixedAttachmentArray<LoadAudit> loadAudit = default;

	public FixedAttachmentArray<StoreAudit> storeAudit = default;

	public PassBreakAudit breakAudit = default;

	public FixedAttachmentArray<PassFragmentData> fragments = default;

	public FixedAttachmentArray<NativePassAttachment> attachments = default;

	public int firstGraphPass = 0;

	public int lastGraphPass = 0;

	public int numGraphPasses = 0;

	public int firstNativeSubPass = 0;

	public int numNativeSubPasses = 0;

	public int width = 0;

	public int height = 0;

	public int volumeDepth = 0;

	public int samples = 0;

	public int shadingRateImageIndex = 0;

	public bool hasDepth = false;

	public bool hasFoveatedRasterization = false;

	public bool hasShadingRateStates = false;

	public ExtendedFeatureFlags extendedFeatureFlags = ExtendedFeatureFlags.None;

	public ShadingRateFragmentSize shadingRateFragmentSize = (ShadingRateFragmentSize)0;

	public ShadingRateCombiner primitiveShadingRateCombiner = (ShadingRateCombiner)0;

	public ShadingRateCombiner fragmentShadingRateCombiner = (ShadingRateCombiner)0;

	public bool hasShadingRateImage => false;

	public NativePassData(ref PassData pass, CompilerContextData ctx)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
	}

	public SubPassFlags GetSubPassFlagForMerging()
	{
		return (SubPassFlags)0;
	}

	public void Clear()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool IsValid()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<PassData> GraphPasses(CompilerContextData ctx, out NativeArray<PassData> actualPasses)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		actualPasses = default;
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly void GetGraphPassNames(CompilerContextData ctx, DynamicArray<Name> dest)
	{
	}

	private static bool CanMergeMSAASamples(ref NativePassData nativePass, ref PassData passToMerge)
	{
		return false;
	}

	private static bool AreExtendedFeatureFlagsCompatible(ExtendedFeatureFlags flags0, ExtendedFeatureFlags flags1)
	{
		return false;
	}

	public static PassBreakAudit CanMerge(CompilerContextData contextData, int activeNativePassId, int passIdToMerge)
	{
		return default;
	}

	private static bool TotalAttachmentsSizeExceedPixelStorageLimit(CompilerContextData contextData, ref NativePassData nativePass, ref FixedAttachmentArray<PassFragmentData> attachmentsToTryAdding)
	{
		return false;
	}

	private static bool CanMergeNativeSubPass(CompilerContextData contextData, ref NativePassData nativePass, ref PassData passToMerge)
	{
		return false;
	}

	public static void TryMergeNativeSubPass(CompilerContextData contextData, ref NativePassData nativePass, ref PassData passToMerge)
	{
	}

	private void AddDepthAttachmentFirstDuringMerge(CompilerContextData contextData, in PassFragmentData depthAttachment)
	{
	}

	public static PassBreakAudit TryMerge(CompilerContextData contextData, int activeNativePassId, int passIdToMerge)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetPassStatesForNativePass(CompilerContextData contextData, int nativePassId)
	{
	}
}
