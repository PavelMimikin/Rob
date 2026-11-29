using System.Collections.Generic;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.UI;

public class RareSpritesViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private RarityItems[] _rarityItems;

	private readonly Dictionary<RarityItem, RarityItems> _rarityItemsDict;

	public RarityItems this[RarityItem rareItem] => null;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
