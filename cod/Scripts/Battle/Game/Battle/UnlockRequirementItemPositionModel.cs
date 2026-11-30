using System.Collections.Generic;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle
{
	public class UnlockRequirementItemPositionModel
	{
		private readonly Dictionary<InventoryItemDescription, List<Vector3>> _unlockRequirementItemEntities;

		public void Add(InventoryItemDescription item, Vector3 position)
		{
		}

		public bool TryGetPosition(InventoryItemDescription item, out Vector3 position)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			position = default(Vector3);
			return false;
		}
	}
}
