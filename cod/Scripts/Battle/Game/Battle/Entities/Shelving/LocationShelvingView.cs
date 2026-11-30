using System;
using UnityEngine;

namespace Game.Battle.Entities.Shelving
{
	[Serializable]
	public class LocationShelvingView
	{
		[SerializeField]
		public ShelvingEntityView View;

		[SerializeField]
		public int EntityId;
	}
}
