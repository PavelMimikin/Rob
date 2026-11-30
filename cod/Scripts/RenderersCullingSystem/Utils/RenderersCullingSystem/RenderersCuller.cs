using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	public class RenderersCuller
	{
		private readonly List<Renderer> _renderers;

		private readonly RenderersVisibility _visibility;

		private readonly int[] _visibilityIndices;

		private NativeArray<float> _renderersSize;

		private NativeArray<float2> _renderersPositionXZ;

		private NativeArray<bool> _renderersCulled;

		private NativeList<int> _renderersToCull;

		private NativeList<int> _renderersToEnable;

		private NativeList<int> _renderersToDisable;

		private RenderersCullingPreset _previousCullingPreset;

		public RenderersCuller(List<Renderer> renderers, RenderersVisibility visibility)
		{
		}

		public JobHandle Update(float2 cameraPositionXZ, float cameraFieldOfView, RenderersCullingPreset cullingPreset, float distance)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public void LateUpdate()
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}
