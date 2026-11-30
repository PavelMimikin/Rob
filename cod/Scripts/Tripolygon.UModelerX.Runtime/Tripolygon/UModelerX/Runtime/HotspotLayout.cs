using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotLayout
	{
		[SerializeField]
		public int LayoutIndex;

		[SerializeField]
		public string LayoutName;

		[SerializeField]
		public List<Vector2> hotspotUVs;

		[SerializeReference]
		public List<HotspotRule> limitRules;

		public HotspotLayout Clone()
		{
			return null;
		}

		public void Copy(HotspotLayout sourceData)
		{
		}

		public void SetRectangle(Vector2 pos0, Vector2 pos1)
		{
		}

		public bool GetOptimal(AABB uvAABB, Vector3[] planePos, Vector2[] planeUV, int[] outlineIndices, PlaneEx plane, float defaultMagnification, out IHotspotFilterRule.Rotation allowRotation, ref float priorty)
		{
			allowRotation = default(IHotspotFilterRule.Rotation);
			return false;
		}

		public AABB GetRectangle()
		{
			return default(AABB);
		}

		public IHotspotFilterRule.Rotation GetRotation(PlaneEx plane)
		{
			return IHotspotFilterRule.Rotation.None;
		}

		public AABB GetDefaultLength(float defaultMagnification)
		{
			return default(AABB);
		}

		public void MoveDelta(Vector2 delta)
		{
		}

		public HotspotRule GetRule(Type hotspotRuleType)
		{
			return null;
		}

		public T GetRule<T>() where T : HotspotRule
		{
			return null;
		}

		public void SetRule(HotspotRule rule)
		{
		}
	}
}
