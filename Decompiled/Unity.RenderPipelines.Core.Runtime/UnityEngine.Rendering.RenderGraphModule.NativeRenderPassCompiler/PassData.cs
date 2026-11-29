using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler;

internal struct PassData
{
	public int passId = 0;

	public RenderGraphPassType type = RenderGraphPassType.Legacy;

	public bool hasFoveatedRasterization = false;

	public ExtendedFeatureFlags extendedFeatureFlags = ExtendedFeatureFlags.None;

	public int tag = 0;

	public ShadingRateFragmentSize shadingRateFragmentSize = (ShadingRateFragmentSize)0;

	public ShadingRateCombiner primitiveShadingRateCombiner = (ShadingRateCombiner)0;

	public ShadingRateCombiner fragmentShadingRateCombiner = (ShadingRateCombiner)0;

	public PassMergeState mergeState = PassMergeState.Begin;

	public int nativePassIndex = 0;

	public int nativeSubPassIndex = 0;

	public int firstInput = 0;

	public int numInputs = 0;

	public int firstOutput = 0;

	public int numOutputs = 0;

	public int firstFragment = 0;

	public int numFragments = 0;

	public int firstFragmentInput = 0;

	public int numFragmentInputs = 0;

	public int firstSampledOnlyRaster = 0;

	public int numSampledOnlyRaster = 0;

	public int firstRandomAccessResource = 0;

	public int numRandomAccessResources = 0;

	public int firstCreate = 0;

	public int numCreated = 0;

	public int firstDestroy = 0;

	public int numDestroyed = 0;

	public int shadingRateImageIndex = 0;

	public int fragmentInfoWidth = 0;

	public int fragmentInfoHeight = 0;

	public int fragmentInfoVolumeDepth = 0;

	public int fragmentInfoSamples = 0;

	public int waitOnGraphicsFencePassId = 0;

	public int awaitingMyGraphicsFencePassId = 0;

	public bool asyncCompute = false;

	public bool hasSideEffects = false;

	public bool culled = false;

	public bool beginNativeSubpass = false;

	public bool fragmentInfoValid = false;

	public bool fragmentInfoHasDepth = false;

	public bool insertGraphicsFence = false;

	public bool hasShadingRateStates = false;

	public bool fragmentInfoHasShadingRateImage => false;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Name GetName(CompilerContextData ctx)
	{
		return default;
	}

	public PassData(in RenderGraphPass pass, int passIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
	}

	public void ResetAndInitialize(in RenderGraphPass pass, int passIndex)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<PassOutputData> Outputs(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<PassInputData> Inputs(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<PassFragmentData> Fragments(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<ResourceHandle> SampledTexturesIfRaster(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly PassFragmentData ShadingRateImage(CompilerContextData ctx)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<PassFragmentData> FragmentInputs(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<ResourceHandle> FirstUsedResources(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public ReadOnlySpan<PassRandomWriteData> RandomWriteTextures(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly ReadOnlySpan<ResourceHandle> LastUsedResources(CompilerContextData ctx)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private bool TrySetupAndValidateFragmentInfo(in ResourceHandle h, CompilerContextData ctx, out string errorMessage)
	{
		errorMessage = null;
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void TryAddFragment(in ResourceHandle h, CompilerContextData ctx, out string errorMessage)
	{
		errorMessage = null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void TryAddFragmentInput(in ResourceHandle h, CompilerContextData ctx, out string errorMessage)
	{
		errorMessage = null;
	}

	internal void AddRandomAccessResource()
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void AddFirstUse(in ResourceHandle h, CompilerContextData ctx)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void AddLastUse(in ResourceHandle h, CompilerContextData ctx)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal readonly bool IsUsedAsFragment(in ResourceHandle h, CompilerContextData ctx)
	{
		return false;
	}

	internal void DisconnectFromResources(CompilerContextData ctx, Stack<ResourceHandle> unusedVersionedResourceIdCullingStack = null, int type = 0)
	{
	}
}
