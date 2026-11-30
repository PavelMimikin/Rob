using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotUVDirectRule : HotspotRule, IHotspotFilterRule
	{
		[SerializeField]
		public bool XPlus;

		[SerializeField]
		public bool XMinus;

		[SerializeField]
		public bool YPlus;

		[SerializeField]
		public bool YMinus;

		[SerializeField]
		public bool ZPlus;

		[SerializeField]
		public bool ZMinus;

		private static float angleTestMin;

		private static float angleTestCenter;

		private static float angleTestMax;

		public override HotspotRule Clone()
		{
			return null;
		}

		public override void Copy(HotspotRule source)
		{
		}

		private static bool AngleTest(float angle)
		{
			return false;
		}

		public IHotspotFilterRule.Rotation GetRotation(PlaneEx plane)
		{
			return IHotspotFilterRule.Rotation.None;
		}

		bool IHotspotFilterRule.Filtered(AABB aabb, Vector3[] planePos, Vector2[] planeUV, int[] outlineIndices, PlaneEx plane, ref IHotspotFilterRule.Rotation allowRotation, ref float priorty)
		{
			return false;
		}
	}
}
