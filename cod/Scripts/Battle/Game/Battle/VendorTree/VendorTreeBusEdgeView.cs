using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.VendorTree
{
	public class VendorTreeBusEdgeView : VendorTreeBaseEdgeView
	{
		[TupleElementNames(new string[] { "parentPort", "leftChildPort", "rightChildPort", "isTop", "hasData" })]
		private ValueTuple<RectTransform, RectTransform, RectTransform, bool, bool> _rebuildData;

		[field: SerializeField]
		private RectTransform Bar { get; set; }

		public void UpdateBus(RectTransform parentPort, RectTransform leftChildPort, RectTransform rightChildPort, bool isTop)
		{
		}

		private void LateUpdate()
		{
		}
	}
}
