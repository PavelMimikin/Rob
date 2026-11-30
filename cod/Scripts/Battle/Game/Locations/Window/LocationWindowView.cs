using System;
using UnityEngine;

namespace Game.Locations.Window
{
	[Serializable]
	public class LocationWindowView
	{
		[SerializeField]
		public WindowView View;

		[SerializeField]
		public int Index;
	}
}
