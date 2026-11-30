using System;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Location.LocationTraders
{
	[BinarySerializable]
	public class NPCConfig
	{
		[CompilerGenerated]
		private readonly Func<NPCDescription> _003CLaptopFunc_003Ek__BackingField;

		public Func<NPCDescription> LaptopFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CLaptopFunc_003Ek__BackingField;
			}
		}

		public NPCDescription Laptop
		{
			get
			{
				return null;
			}
		}

		public NPCConfig(Func<NPCDescription> laptopFunc)
		{
		}
	}
}
