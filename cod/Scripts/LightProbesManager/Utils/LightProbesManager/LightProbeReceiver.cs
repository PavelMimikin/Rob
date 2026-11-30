using System.Collections.Generic;
using UnityEngine;
using Utils.Geometry;

namespace Utils.LightProbesManager
{
	public class LightProbeReceiver : MonoBehaviour
	{
		private static MaterialPropertyBlock _mpb;

		[field: SerializeField]
		public Transform OBBCenter { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Если AnchorOverride null то для расчета значения пробы используется центр OrientedBoundingBoxData иначе позиция AnchorOverride.")]
		public Transform AnchorOverride { get; private set; }

		public ISharedMaterialsProvider SharedMaterialsProvider { get; private set; }

		public OrientedBoundingBoxData OrientedBoundingBoxData { get; private set; }

		public LightProbesTwoSidedData LightProbesTwoSidedData { get; private set; }

		public float RoomIntersectionFactor { get; set; }

		public int LightProbesGraphicsBufferId { get; set; }

		public void Initialize(ISharedMaterialsProvider sharedMaterialsProvider, OrientedBoundingBoxData orientedBoundingBoxData, LightProbesTwoSidedData lightProbesTwoSidedData = default(LightProbesTwoSidedData))
		{
		}

		public void SetLightProbesBufferId(int id, LightProbesTwoSidedData lightProbesTwoSidedData = default(LightProbesTwoSidedData))
		{
		}

		public void SetLightProbesBufferUsed(bool value)
		{
		}

		private void SetLightProbesBufferIdMaterial(int id, LightProbesTwoSidedData lightProbesTwoSidedData)
		{
		}

		private void SetLightProbesBufferUsedMaterial(bool value)
		{
		}

		private void SetLightProbesBufferIdMPB(List<Renderer> renderers, int id, LightProbesTwoSidedData lightProbesTwoSidedData)
		{
		}

		private void SetLightProbesBufferUsedMPB(List<Renderer> renderers, bool value)
		{
		}

		public void DrawUsingGizmos(bool selected)
		{
		}
	}
}
