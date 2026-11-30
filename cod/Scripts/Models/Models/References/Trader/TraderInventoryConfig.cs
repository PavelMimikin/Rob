using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Trader
{
	[BinarySerializable]
	public class TraderInventoryConfig
	{
		[CompilerGenerated]
		private readonly Func<TraderInventoryDescription> _003CLaptopFunc_003Ek__BackingField;

		public Func<TraderInventoryDescription> LaptopFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptopFunc_003Ek__BackingField;
			}
		}

		public TraderInventoryDescription Laptop
		{
			get
			{
				return null;
			}
		}

		public TraderInventoryConfig(Func<TraderInventoryDescription> laptopFunc)
		{
		}
	}
}
