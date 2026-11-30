using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.ShadowsCullingSystem
{
	public class ShadowsCuller
	{
		private readonly List<MeshRenderer> _renderers;

		private NativeArray<ShadowCastingMode> _renderersDefaultCastingMode;

		private NativeArray<ShadowCastingMode> _renderersCurrentCastingMode;

		private NativeArray<Bounds> _renderersBounds;

		private NativeList<int> _renderersToEnable;

		private NativeList<int> _renderersToDisable;

		public ShadowsCuller(List<MeshRenderer> renderers)
		{
		}

		public JobHandle Update(Camera camera, float shadowsCullDistanceSq)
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
