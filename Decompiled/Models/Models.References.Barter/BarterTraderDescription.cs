using System;
using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Barter;

[BinarySerializable]
public class BarterTraderDescription : MyEnumItem
{
	public Lazy<IReadOnlyList<BarterRecipeDescription>> LazyBarterRecipeDescriptions { get; }

	public IReadOnlyList<BarterRecipeDescription> BarterRecipeDescriptions => null;

	public BarterTraderDescription(string id, int index, Lazy<IReadOnlyList<BarterRecipeDescription>> lazyBarterRecipeDescriptions)
		: base(null, 0)
	{
	}
}
