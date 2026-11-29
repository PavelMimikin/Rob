using System;
using System.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal;

internal struct AdditionalLightsShadowAtlasLayout(UniversalLightData lightData, UniversalShadowData shadowData, UniversalCameraData cameraData)
{
	internal struct ShadowResolutionRequest
	{
		[Flags]
		private enum SettingsOptions : ushort
		{
			None = 0,
			SoftShadow = 1,
			PointLightShadow = 2,
			All = ushort.MaxValue
		}

		public ushort visibleLightIndex;

		public ushort perLightShadowSliceIndex;

		public ushort requestedResolution;

		public ushort offsetX;

		public ushort offsetY;

		public ushort allocatedResolution;

		private SettingsOptions m_ShadowProperties;

		public bool softShadow
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool pointLightShadow
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}

	private static List<RectInt> s_UnusedAtlasSquareAreas;

	private static List<ShadowResolutionRequest> s_ShadowResolutionRequests;

	private static float[] s_VisibleLightIndexToCameraSquareDistance;

	private static Func<ShadowResolutionRequest, ShadowResolutionRequest, int> s_CompareShadowResolutionRequest;

	private static ShadowResolutionRequest[] s_SortedShadowResolutionRequests;

	private NativeArray<ShadowResolutionRequest> m_SortedShadowResolutionRequests = default;

	private NativeArray<int> m_VisibleLightIndexToSortedShadowResolutionRequestsFirstSliceIndex = default;

	private int m_TotalShadowSlicesCount = 0;

	private int m_TotalShadowResolutionRequestCount = 0;

	private bool m_TooManyShadowMaps = false;

	private int m_ShadowSlicesScaleFactor = 0;

	private int m_AtlasSize = 0;

	public int GetTotalShadowSlicesCount()
	{
		return 0;
	}

	public int GetTotalShadowResolutionRequestCount()
	{
		return 0;
	}

	public bool HasTooManyShadowMaps()
	{
		return false;
	}

	public int GetShadowSlicesScaleFactor()
	{
		return 0;
	}

	public int GetAtlasSize()
	{
		return 0;
	}

	public bool HasSpaceForLight(int originalVisibleLightIndex)
	{
		return false;
	}

	public ShadowResolutionRequest GetSortedShadowResolutionRequest(int sortedShadowResolutionRequestIndex)
	{
		return default;
	}

	public ShadowResolutionRequest GetSliceShadowResolutionRequest(int originalVisibleLightIndex, int sliceIndex)
	{
		return default;
	}

	public static void ClearStaticCaches()
	{
	}

	private static int EstimateScaleFactorNeededToFitAllShadowsInAtlas(in NativeArray<ShadowResolutionRequest> shadowResolutionRequests, int endIndex, int atlasSize)
	{
		return 0;
	}

	private static Func<ShadowResolutionRequest, ShadowResolutionRequest, int> CreateCompareShadowResolutionRequesPredicate()
	{
		return null;
	}
}
