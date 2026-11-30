using System;
using ColorTheme;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.UI
{
	[Serializable]
	public class RarityItems
	{
		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public PaletteColor RarityColor { get; private set; }
	}
}
