using System;
using ColorTheme;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.Rare
{
	[Serializable]
	public class ColorByRare
	{
		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float NormalizedHeight { get; private set; }

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public PaletteColor Color { get; private set; }
	}
}
