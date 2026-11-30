using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotLengthRule : HotspotRule, IHotspotFilterRule
	{
		[SerializeField]
		public bool IsEnableMinU;

		[SerializeField]
		public float MinU;

		[SerializeField]
		public bool IsEnableMinV;

		[SerializeField]
		public float MinV;

		[SerializeField]
		public bool IsEnableMaxU;

		[SerializeField]
		public float MaxU;

		[SerializeField]
		public bool IsEnableMaxV;

		[SerializeField]
		public float MaxV;

		public override HotspotRule InitRule(UModelerXHotspot ActiveHotspot, HotspotLayout hotspotLayout)
		{
			return null;
		}

		bool IHotspotFilterRule.Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, int[] outlineIndices, PlaneEx plane, ref IHotspotFilterRule.Rotation allowRotation, ref float priorty)
		{
			return false;
		}

		IHotspotFilterRule.Rotation IHotspotFilterRule.GetRotation(PlaneEx plane)
		{
			return IHotspotFilterRule.Rotation.None;
		}

		public static float GabPriority(Vector2 aabbSize, AABB lengthRule)
		{
			return 0f;
		}

		public static bool FilterRule(Vector2 uvAABBSize, AABB lengthRule, ref IHotspotFilterRule.Rotation allowRotation, ref float priorty)
		{
			return false;
		}

		public override HotspotRule Clone()
		{
			return null;
		}

		public override void Copy(HotspotRule source)
		{
		}
	}
}
