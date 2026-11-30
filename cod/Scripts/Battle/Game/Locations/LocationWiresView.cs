using System;
using System.Collections.Generic;
using UnityEngine;
using Utils.Wires;

namespace Game.Locations
{
	[Serializable]
	public class LocationWiresView
	{
		[SerializeField]
		public Material Material;

		[SerializeField]
		public WireAnimationSettings Settings;

		[SerializeField]
		public List<MeshRenderer> Wires;
	}
}
