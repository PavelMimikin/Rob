using System;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.WeightItems
{
	[BinarySerializable]
	public class WeightItem<T> where T : class, IEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CWeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<T> _003CItemFunc_003Ek__BackingField;

		public int Weight
		{
			[CompilerGenerated]
			get
			{
				return _003CWeight_003Ek__BackingField;
			}
		}

		public Func<T> ItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CItemFunc_003Ek__BackingField;
			}
		}

		public T Item
		{
			get
			{
				return null;
			}
		}

		public WeightItem(int weight, Func<T> itemFunc)
		{
		}

		public static WeightItem<T> New(int weight, T item)
		{
			return null;
		}
	}
}
