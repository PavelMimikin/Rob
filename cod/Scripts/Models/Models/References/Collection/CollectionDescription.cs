using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Cargo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Collection
{
	[BinarySerializable]
	public class CollectionDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CollectionRequiredItem>> _003CItemListCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CRewardFunc_003Ek__BackingField;

		public IReadOnlyList<CollectionRequiredItem> ItemList
		{
			get
			{
				return null;
			}
		}

		public CargoDescription Reward
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyList<CollectionRequiredItem>> ItemListCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CItemListCollection_003Ek__BackingField;
			}
		}

		public Func<CargoDescription> RewardFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CRewardFunc_003Ek__BackingField;
			}
		}

		public CollectionDescription(string id, int index, Lazy<IReadOnlyList<CollectionRequiredItem>> itemListCollection, Func<CargoDescription> rewardFunc)
			: base(null, 0)
		{
		}
	}
}
