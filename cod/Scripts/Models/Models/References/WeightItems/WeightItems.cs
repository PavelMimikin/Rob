using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.WeightItems
{
	[BinarySerializable]
	public class WeightItems<T> where T : class, IEnumItem
	{
		private readonly float _emptyProbability;

		[CompilerGenerated]
		private readonly int _003CEmptyWeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CWeightTotal_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<WeightItem<T>> _003CItems_003Ek__BackingField;

		public int EmptyWeight
		{
			[CompilerGenerated]
			get
			{
				return _003CEmptyWeight_003Ek__BackingField;
			}
		}

		public int WeightTotal
		{
			[CompilerGenerated]
			get
			{
				return _003CWeightTotal_003Ek__BackingField;
			}
		}

		public IReadOnlyList<WeightItem<T>> Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public WeightItems(int emptyWeight, IReadOnlyList<WeightItem<T>> items)
		{
		}

		public bool TryGetItem(Random random, out T item)
		{
			item = null;
			return false;
		}
	}
}
