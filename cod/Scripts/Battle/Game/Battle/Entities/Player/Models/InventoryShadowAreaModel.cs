using UnityEngine;

namespace Game.Battle.Entities.Player.Models
{
	public class InventoryShadowAreaModel
	{
		public bool IsItemInBound { get; set; }

		public Vector2Int Position { get; set; }

		public Vector2Int Size { get; set; }

		public bool IsValid { get; set; }

		public Vector2Int SlotPosition { get; set; }

		public bool IsVisible { get; set; }

		public void Clear()
		{
		}
	}
}
