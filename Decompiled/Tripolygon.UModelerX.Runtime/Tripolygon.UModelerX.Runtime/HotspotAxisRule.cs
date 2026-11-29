using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class HotspotAxisRule : HotspotRule, IHotspotFilterRule
{
	public enum HotspotAxis
	{
		TopOnly,
		BottomOnly,
		TopBottom,
		SideOnly,
		TopSide,
		BottomSide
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
