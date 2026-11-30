using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotFitRule : HotspotRule
	{
		public enum FitType
		{
			Fit = 0,
			Anchor = 1
		}

		[SerializeField]
		public FitType Type;

		[SerializeField]
		public bool LeftBottom;

		[SerializeField]
		public bool RightBottom;

		[SerializeField]
		public bool RightTop;

		[SerializeField]
		public bool LeftTop;

		public override HotspotRule Clone()
		{
			return null;
		}

		public override void Copy(HotspotRule source)
		{
		}
	}
}
