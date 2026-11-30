using System.Collections.Generic;
using UnityEngine;

namespace Game.Rendering.OutZones
{
	public static class OutZonesStencilViewHolder
	{
		private static readonly List<OutZonesStencilView> _stencilViews;

		private static bool _isStancilEnabled;

		[RuntimeInitializeOnLoadMethod(/*Could not decode attribute arguments.*/)]
		private static void Reset()
		{
		}

		public static void Add(OutZonesStencilView outZonesStencilView)
		{
		}

		public static void Remove(OutZonesStencilView outZonesStencilView)
		{
		}

		public static void UpdateStencilState(bool isStencilEnabled)
		{
		}
	}
}
