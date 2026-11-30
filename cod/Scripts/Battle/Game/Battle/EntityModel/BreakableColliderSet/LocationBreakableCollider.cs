using System;
using UnityEngine;

namespace Game.Battle.EntityModel.BreakableColliderSet
{
	[Serializable]
	public class LocationBreakableCollider
	{
		[SerializeField]
		public BreakableColliderView View;

		[SerializeField]
		public int BodyId;

		[SerializeField]
		public int AutoLootEntityId;
	}
}
