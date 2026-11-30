using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Barter
{
	[BinarySerializable]
	public class BarterTraderDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<BarterRecipeDescription>> _003CLazyBarterRecipeDescriptions_003Ek__BackingField;

		public Lazy<IReadOnlyList<BarterRecipeDescription>> LazyBarterRecipeDescriptions
		{
			[CompilerGenerated]
			get
			{
				return _003CLazyBarterRecipeDescriptions_003Ek__BackingField;
			}
		}

		public IReadOnlyList<BarterRecipeDescription> BarterRecipeDescriptions
		{
			get
			{
				return null;
			}
		}

		public BarterTraderDescription(string id, int index, Lazy<IReadOnlyList<BarterRecipeDescription>> lazyBarterRecipeDescriptions)
			: base(null, 0)
		{
		}
	}
}
