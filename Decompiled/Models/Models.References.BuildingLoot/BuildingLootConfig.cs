using System;
using Models.References.BuilderLoot;
using References.Attributes;

namespace Models.References.BuildingLoot;

[BinarySerializable]
public class BuildingLootConfig
{
	public int MaxCount { get; }

	public long Lifetime { get; }

	public Func<BuilderLootDescription> BuilderLootFunc { get; }

	public BuilderLootDescription BuilderLoot => null;

	public BuildingLootConfig(int maxCount, long lifetime, Func<BuilderLootDescription> builderLootFunc)
	{
	}
}
