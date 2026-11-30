using System;
using System.Runtime.CompilerServices;
using Models.References.BuilderLoot;
using References.Attributes;

namespace Models.References.BuildingLoot
{
	[BinarySerializable]
	public class BuildingLootConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CLifetime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<BuilderLootDescription> _003CBuilderLootFunc_003Ek__BackingField;

		public int MaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCount_003Ek__BackingField;
			}
		}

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

		public BuildingLootConfig(int maxCount, long lifetime, Func<BuilderLootDescription> builderLootFunc)
		{
		}
	}
}
