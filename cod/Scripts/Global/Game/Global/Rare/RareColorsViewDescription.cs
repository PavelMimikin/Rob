using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ColorTheme;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.Rare
{
	[CreateAssetMenu(fileName = "RareColorsViewDescription", menuName = "ScriptableObjects/RareStyles/RareColorsViewDescription", order = 0)]
	public class RareColorsViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private ColorByRare[] _colorsByRare;

		[TupleElementNames(new string[] { "rareColor", "normalizedHeight" })]
		private readonly Dictionary<RarityItem, ValueTuple<PaletteColor, float>> _colorsAndNormalizedHeights;

		public PaletteColor GetColor(RarityItem rare)
		{
			return null;
		}

		public float GetNormalizedHeight(RarityItem rare)
		{
			return 0f;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
