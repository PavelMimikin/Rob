using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;
using Utils.RealtimeLights;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers
{
	public class OccludeeRendererLights : OccludeeRendererBase, IRealtimeLightsController
	{
		[IsReadOnly]
		private struct LightOcclusionShape
		{
			public readonly float3 LocalCenter;

			public readonly float3 Scale;

			public LightOcclusionShape(float3 localCenter, float3 scale)
			{
				LocalCenter = default(float3);
				Scale = default(float3);
			}
		}

		private const float _minimumBoundsSize = 0.01f;

		private readonly RealtimeLightsSettings _defaultSettings;

		private readonly HashSet<RealtimeLight> _registeredLights;

		private readonly Dictionary<RealtimeLight, bool> _pendingRegistrationStates;

		private readonly List<RealtimeLight> _activeLights;

		private readonly Dictionary<RealtimeLight, int> _activeLightIds;

		private readonly HashSet<RealtimeLight> _lightsWithChangedIntensity;

		private readonly List<Transform> _activeLightTransforms;

		private readonly List<LightOcclusionShape> _lightShapes;

		private readonly List<Vector3> _lightPositions;

		private readonly List<Quaternion> _lightRotations;

		private NativeList<OcclusionObject> _lightOccludees;

		private NativeList<OccludeeScreenSizeCullingMode> _lightOccludeesScreenSizeCullingMode;

		private NativeList<bool> _lightsVisible;

		private NativeList<RealtimeLightData> _lightDatas;

		private NativeList<RealtimeLightChange> _lightChanges;

		private TransformAccessArray _lightTransforms;

		private bool _additionalLightsEnabled;

		public OccludeeRendererLights(RealtimeLightsSettings defaultSettings)
		{
		}

		public void SetAdditionalLightsEnabled(bool additionalLightsEnabled)
		{
		}

		public JobHandle ScheduleLightsUpdate(float3 cameraPosition, JobHandle occlusionJobHandle)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(JobHandle);
		}

		public override void ChangeRenderersVisibility()
		{
		}

		public override void RecalculateBoundsAndOBBsIfObjectsMoved()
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

		void IRealtimeLightsController.Register(RealtimeLight realtimeLight)
		{
		}

		void IRealtimeLightsController.UnRegister(RealtimeLight realtimeLight)
		{
		}

		void IRealtimeLightsController.UpdateDefaultIntensity(RealtimeLight realtimeLight)
		{
		}

		private void Register(RealtimeLight realtimeLight)
		{
		}

		private void Unregister(RealtimeLight realtimeLight)
		{
		}

		private void UpdateDefaultIntensity(RealtimeLight realtimeLight)
		{
		}

		private void ApplyPendingRegistrationChanges()
		{
		}

		private void AddActiveLight(RealtimeLight realtimeLight)
		{
		}

		private void RemoveActiveLight(RealtimeLight realtimeLight)
		{
		}

		private void EnsureCapacity(int requiredCapacity)
		{
		}

		private void ApplyChangedDefaultIntensities()
		{
		}

		[Conditional("UNITY_EDITOR")]
		private void ActualizeLightsSettings()
		{
		}

		private void ChangeLightsVisibility(NativeList<int> lightIds, bool isVisible)
		{
		}

		private void ApplyLightVisibility(int id)
		{
		}

		private void RestoreLights()
		{
		}

		private static bool IsActive(RealtimeLight realtimeLight)
		{
			return false;
		}

		private static LightOcclusionShape CreateLightShape(Light light)
		{
			return default(LightOcclusionShape);
		}

		private static OcclusionObject CreateOcclusionObject(Vector3 position, Quaternion rotation, LightOcclusionShape shape)
		{
			return default(OcclusionObject);
		}
	}
}
