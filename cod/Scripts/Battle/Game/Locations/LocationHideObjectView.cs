using System;
using UnityEngine;

namespace Game.Locations
{
	[Serializable]
	public class LocationHideObjectView
	{
		[SerializeField]
		public string Id;

		[SerializeField]
		public int EntityId;

		[SerializeField]
		public HideObjectView View;
	}
}
