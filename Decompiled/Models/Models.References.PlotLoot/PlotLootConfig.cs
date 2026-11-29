using System;
using Models.References.BuilderLoot;
using References.Attributes;

namespace Models.References.PlotLoot;

[BinarySerializable]
public class PlotLootConfig
{
	public long Lifetime { get; }

	public Func<BuilderLootDescription> BuilderLootFunc { get; }

	public BuilderLootDescription BuilderLoot => null;

	public PlotLootConfig(long lifetime, Func<BuilderLootDescription> builderLootFunc)
	{
	}
}
