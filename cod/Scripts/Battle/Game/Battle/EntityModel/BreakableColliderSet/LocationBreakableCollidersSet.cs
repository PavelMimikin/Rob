using System;
using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	[Serializable]
	public class LocationBreakableCollidersSet
	{
		[SerializeField]
		public LocationBreakableCollider[] Colliders;

		[SerializeField]
		public string Id;
	}
}
