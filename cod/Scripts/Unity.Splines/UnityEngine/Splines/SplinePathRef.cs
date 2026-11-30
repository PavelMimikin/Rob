using System;
using System.Collections.Generic;

namespace UnityEngine.Splines
{
	[Serializable]
	internal class SplinePathRef
	{
		[Serializable]
		public class SliceRef
		{
			[SerializeField]
			public int Index;

			[SerializeField]
			public SplineRange Range;

			public SliceRef(int splineIndex, SplineRange range)
			{
			}
		}

		[SerializeField]
		public SliceRef[] Splines;

		public SplinePathRef()
		{
		}

		public SplinePathRef(IEnumerable<SliceRef> slices)
		{
		}
	}
}
