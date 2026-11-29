using System;
using System.Collections.Generic;
using Models.References.Cargo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Collection;

[BinarySerializable]
public class CollectionDescription : MyEnumItem
{
	public IReadOnlyList<CollectionRequiredItem> ItemList => null;

	public CargoDescription Reward => null;

	public Lazy<IReadOnlyList<CollectionRequiredItem>> ItemListCollection { get; }

	public Func<CargoDescription> RewardFunc { get; }

	public CollectionDescription(string id, int index, Lazy<IReadOnlyList<CollectionRequiredItem>> itemListCollection, Func<CargoDescription> rewardFunc)
		: base(null, 0)
	{
	}
}
