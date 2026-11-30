using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule.NativeRenderPassCompiler
{
	internal struct PassData
	{
		public int passId;

		public RenderGraphPassType type;

		public bool hasFoveatedRasterization;

		public ExtendedFeatureFlags extendedFeatureFlags;

		public int tag;

		public ShadingRateFragmentSize shadingRateFragmentSize;

		public ShadingRateCombiner primitiveShadingRateCombiner;

		public ShadingRateCombiner fragmentShadingRateCombiner;

		public PassMergeState mergeState;

		public int nativePassIndex;

		public int nativeSubPassIndex;

		public int firstInput;

		public int numInputs;

		public int firstOutput;

		public int numOutputs;

		public int firstFragment;

		public int numFragments;

		public int firstFragmentInput;

		public int numFragmentInputs;

		public int firstSampledOnlyRaster;

		public int numSampledOnlyRaster;

		public int firstRandomAccessResource;

		public int numRandomAccessResources;

		public int firstCreate;

		public int numCreated;

		public int firstDestroy;

		public int numDestroyed;

		public int shadingRateImageIndex;

		public int fragmentInfoWidth;

		public int fragmentInfoHeight;

		public int fragmentInfoVolumeDepth;

		public int fragmentInfoSamples;

		public int waitOnGraphicsFencePassId;

		public int awaitingMyGraphicsFencePassId;

		public bool asyncCompute;

		public bool hasSideEffects;

		public bool culled;

		public bool beginNativeSubpass;

		public bool fragmentInfoValid;

		public bool fragmentInfoHasDepth;

		public bool insertGraphicsFence;

		public bool hasShadingRateStates;

		public bool fragmentInfoHasShadingRateImage
		{
			get
			{
				return false;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Name GetName(CompilerContextData ctx)
		{
			return default(Name);
		}

		public PassData([In][IsReadOnly] ref RenderGraphPass pass, int passIndex)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			passId = 0;
			type = RenderGraphPassType.Legacy;
			hasFoveatedRasterization = false;
			extendedFeatureFlags = ExtendedFeatureFlags.None;
			tag = 0;
			shadingRateFragmentSize = (ShadingRateFragmentSize)0;
			primitiveShadingRateCombiner = (ShadingRateCombiner)0;
			fragmentShadingRateCombiner = (ShadingRateCombiner)0;
			mergeState = PassMergeState.Begin;
			nativePassIndex = 0;
			nativeSubPassIndex = 0;
			firstInput = 0;
			numInputs = 0;
			firstOutput = 0;
			numOutputs = 0;
			firstFragment = 0;
			numFragments = 0;
			firstFragmentInput = 0;
			numFragmentInputs = 0;
			firstSampledOnlyRaster = 0;
			numSampledOnlyRaster = 0;
			firstRandomAccessResource = 0;
			numRandomAccessResources = 0;
			firstCreate = 0;
			numCreated = 0;
			firstDestroy = 0;
			numDestroyed = 0;
			shadingRateImageIndex = 0;
			fragmentInfoWidth = 0;
			fragmentInfoHeight = 0;
			fragmentInfoVolumeDepth = 0;
			fragmentInfoSamples = 0;
			waitOnGraphicsFencePassId = 0;
			awaitingMyGraphicsFencePassId = 0;
			asyncCompute = false;
			hasSideEffects = false;
			culled = false;
			beginNativeSubpass = false;
			fragmentInfoValid = false;
			fragmentInfoHasDepth = false;
			insertGraphicsFence = false;
			hasShadingRateStates = false;
		}

		public void ResetAndInitialize([In][IsReadOnly] ref RenderGraphPass pass, int passIndex)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpan<PassOutputData> Outputs(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<PassOutputData>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpan<PassInputData> Inputs(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<PassInputData>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpan<PassFragmentData> Fragments(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<PassFragmentData>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpan<ResourceHandle> SampledTexturesIfRaster(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<ResourceHandle>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public PassFragmentData ShadingRateImage(CompilerContextData ctx)
		{
			return default(PassFragmentData);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpan<PassFragmentData> FragmentInputs(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<PassFragmentData>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpan<ResourceHandle> FirstUsedResources(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<ResourceHandle>);
		}

		public ReadOnlySpan<PassRandomWriteData> RandomWriteTextures(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<PassRandomWriteData>);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		public ReadOnlySpan<ResourceHandle> LastUsedResources(CompilerContextData ctx)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ReadOnlySpan<ResourceHandle>);
		}

		private bool TrySetupAndValidateFragmentInfo([In][IsReadOnly] ref ResourceHandle h, CompilerContextData ctx, out string errorMessage)
		{
			errorMessage = null;
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void TryAddFragment([In][IsReadOnly] ref ResourceHandle h, CompilerContextData ctx, out string errorMessage)
		{
			errorMessage = null;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void TryAddFragmentInput([In][IsReadOnly] ref ResourceHandle h, CompilerContextData ctx, out string errorMessage)
		{
			errorMessage = null;
		}

		internal void AddRandomAccessResource()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void AddFirstUse([In][IsReadOnly] ref ResourceHandle h, CompilerContextData ctx)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal void AddLastUse([In][IsReadOnly] ref ResourceHandle h, CompilerContextData ctx)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[IsReadOnly]
		internal bool IsUsedAsFragment([In][IsReadOnly] ref ResourceHandle h, CompilerContextData ctx)
		{
			return false;
		}

		internal void DisconnectFromResources(CompilerContextData ctx, Stack<ResourceHandle> unusedVersionedResourceIdCullingStack = null, int type = 0)
		{
		}
	}
}
