using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotAxisRule : HotspotRule, IHotspotFilterRule
	{
		public enum HotspotAxis
		{
			TopOnly = 0,
			BottomOnly = 1,
			TopBottom = 2,
			SideOnly = 3,
			TopSide = 4,
			BottomSide = 5
		}

		[SerializeField]
		public HotspotAxis AxisType;

		[SerializeField]
		public float LimitAngle;

		public override HotspotRule InitRule(UModelerXHotspot ActiveHotspot, HotspotLayout hotspotLayout)
		{
			return null;
		}

		IHotspotFilterRule.Rotation IHotspotFilterRule.GetRotation(PlaneEx plane)
		{
			return IHotspotFilterRule.Rotation.None;
		}

		bool IHotspotFilterRule.Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, int[] outlineIndices, PlaneEx plane, ref IHotspotFilterRule.Rotation allowRotation, ref float priorty)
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
