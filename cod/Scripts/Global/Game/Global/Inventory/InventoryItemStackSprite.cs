using System;
using UnityEngine;

namespace Game.Global.Inventory
{
	[Serializable]
	public class InventoryItemStackSprite
	{
		[field: SerializeField]
		public int MinCount { get; private set; }

		[field: SerializeField]
		public Sprite Sprite { get; private set; }
	}
}
