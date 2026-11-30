using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeEdgeView : VendorTreeBaseEdgeView
	{
		[TupleElementNames(new string[] { "childTransform", "parentTransform", "hasData" })]
		private ValueTuple<RectTransform, RectTransform, bool> _rebuildData;

		public void UpdateEdge(RectTransform childTransform, RectTransform parentTransform)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
