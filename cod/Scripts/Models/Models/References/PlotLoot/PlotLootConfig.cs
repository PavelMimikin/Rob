using System;
using System.Runtime.CompilerServices;
using Models.References.BuilderLoot;
using References.Attributes;

namespace Models.References.PlotLoot
{
	[BinarySerializable]
	public class PlotLootConfig
	{
		[CompilerGenerated]
		private readonly long _003CLifetime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BuilderLootDescription> _003CBuilderLootFunc_003Ek__BackingField;

		public long Lifetime
		{
			[CompilerGenerated]
			get
			{
				return _003CLifetime_003Ek__BackingField;
			}
		}

		public Func<BuilderLootDescription> BuilderLootFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderLootFunc_003Ek__BackingField;
			}
		}

		public BuilderLootDescription BuilderLoot
		{
			get
			{
				return null;
			}
		}

		public PlotLootConfig(long lifetime, Func<BuilderLootDescription> builderLootFunc)
		{
		}
	}
}
