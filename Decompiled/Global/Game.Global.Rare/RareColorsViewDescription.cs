using System.Collections.Generic;
using ColorTheme;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.Rare;

[CreateAssetMenu(fileName = "RareColorsViewDescription", menuName = "ScriptableObjects/RareStyles/RareColorsViewDescription", order = 0)]
public class RareColorsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private ColorByRare[] _colorsByRare;

	private readonly Dictionary<RarityItem, (PaletteColor rareColor, float normalizedHeight)> _colorsAndNormalizedHeights;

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
