using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers
{
	public class OccludeeRendererDynamicObjects : OccludeeRendererBase
	{
		private readonly HashSet<SoftwareOcclusionDynamicOccludee> _registeredOccludees;

		private readonly Dictionary<SoftwareOcclusionDynamicOccludee, bool> _pendingRegistrationStates;

		private readonly List<SoftwareOcclusionDynamicOccludee> _activeOccludees;

		private readonly Dictionary<SoftwareOcclusionDynamicOccludee, int> _activeOccludeeIds;

		private readonly List<int> _occludeesWithChangedRendererState;

		private readonly List<Transform> _activeOccludeeTransforms;

		private readonly List<Matrix4x4> _activeOccludeeLocalToWorldMatrices;

		private readonly List<bool> _shadowOccludeesDirty;

		private readonly List<bool> _rendererStateChanged;

		private NativeList<OcclusionObject> _dynamicOccludees;

		private NativeList<OccludeeScreenSizeCullingMode> _dynamicOccludeesScreenSizeCullingMode;

		private NativeList<bool> _renderersVisible;

		private NativeList<bool> _renderersShadowsVisible;

		private NativeList<OcclusionObject> _shadowOccludees;

		private NativeList<Bounds> _shadowOccludeesBounds;

		private float3 _previousShadowLightForward;

		private bool _shadowLightDirectionInitialized;

		public static OccludeeRendererDynamicObjects Instance { get; private set; }

		public NativeArray<OcclusionObject> ShadowOccludees
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<OcclusionObject>);
			}
		}

		public NativeArray<Bounds> ShadowOccludeesBounds
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<Bounds>);
			}
		}

		public NativeArray<bool> RenderersShadowsVisible
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(NativeArray<bool>);
			}
		}

		public void Register(SoftwareOcclusionDynamicOccludee occludee)
		{
		}

		public void Unregister(SoftwareOcclusionDynamicOccludee occludee)
		{
		}

		public override void ChangeRenderersVisibility()
		{
		}

		public void ChangeShadowsVisibility(NativeList<int> renderersToEnableShadows, NativeList<int> renderersToDisableShadows)
		{
		}

		public void ApplyRendererStateChanges()
		{
		}

		public override void RecalculateBoundsAndOBBsIfObjectsMoved()
		{
		}

		public void UpdateShadowOccludees(float3 lightForward)
		{
		}

		protected override NativeArray<bool> GetRenderersVisible()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<bool>);
		}

		protected override NativeArray<OcclusionObject> GetOccludees()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<OcclusionObject>);
		}

		protected override NativeArray<OccludeeScreenSizeCullingMode> GetOccludeesScreenSizeCullingMode()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<OccludeeScreenSizeCullingMode>);
		}

		public override void Dispose(JobHandle jobHandle)
		{
		}

		private void ChangeVisibility(NativeList<int> occludeeIds, bool isVisible)
		{
		}

		private void ChangeShadowVisibility(NativeList<int> occludeeIds, bool isVisible)
		{
		}

		private void MarkRendererStateChanged(int index)
		{
		}

		private void ApplyPendingRegistrationChanges()
		{
		}

		private void AddActiveOccludee(SoftwareOcclusionDynamicOccludee occludee)
		{
		}

		private void RemoveActiveOccludee(SoftwareOcclusionDynamicOccludee occludee)
		{
		}

		private void RemapChangedRendererStateIndex(int removedIndex, int lastIndex)
		{
		}

		private void EnsureCapacity(int requiredCapacity)
		{
		}
	}
}
