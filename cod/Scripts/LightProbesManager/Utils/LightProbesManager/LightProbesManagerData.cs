using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;
using Utils.Geometry;
using Utils.LightProbesManager.Jobs;

namespace Utils.LightProbesManager
{
	public class LightProbesManagerData
	{
		private readonly Action<LightProbeReceiver> _registerLightProbeReceiver;

		public readonly Dictionary<LightProbeReceiver, int> LightProbeReceiverToArrayId;

		public readonly Dictionary<int, LightProbeReceiver> ArrayIdToLightProbeReceiver;

		public NativeArray<OrientedBoundingBox> Rooms;

		public TransformAccessArray LightProbeReceiversTransforms;

		public NativeList<LightProbeReceiverData> LightProbeReceiverDatas;

		public NativeList<LightProbeChange> LightProbeChanges;

		public NativeArray<LightAndOcclusionProbeData> LightAndOcclusionProbesDatas;

		public bool NeedToUpdateGraphicsBuffer;

		private GraphicsBuffer _oldBoundLightAndOcclusionProbesDataGraphicsBuffer;

		private readonly Dictionary<LightProbeReceiver, Action> _lightProbeReceiverToOnMaterialsUpdated;

		private readonly HashSet<LightProbeReceiver> _lightProbeReceiversWaitingForData;

		public GraphicsBuffer LightAndOcclusionProbesDataGraphicsBuffer { get; private set; }

		public LightProbesManagerData(int initialLightProbesReceiversCapacity, OrientedBoundingBoxData[] roomsObBsDatas, Action<LightProbeReceiver> registerLightProbeReceiver)
		{
		}

		public void Register(LightProbeReceiver lightProbeReceiver)
		{
		}

		private void EnsureLightProbesReceiversCapacity(int requiredCapacity)
		{
		}

		private static GraphicsBuffer CreateLightAndOcclusionProbesDataGraphicsBuffer(int capacity)
		{
			return null;
		}

		public void Unregister(LightProbeReceiver lightProbeReceiver)
		{
		}

		public void MarkLightProbeReceiverDataReady(LightProbeReceiver lightProbeReceiver)
		{
		}

		public void ReleaseOldBufferIfNeeded()
		{
		}

		public void Dispose(JobHandle jobHandle)
		{
		}
	}
}
