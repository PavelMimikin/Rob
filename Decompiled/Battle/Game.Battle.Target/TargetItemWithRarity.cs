using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using Models.References.Inventory;

namespace Game.Battle.Target;

public record TargetItemWithRarity(TargetName Item, RarityItem Rarity) : TargetName(null)
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public TargetName Item { get; set; }

	public RarityItem Rarity { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(TargetItemWithRarity? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected TargetItemWithRarity(TargetItemWithRarity original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out TargetName Item, out RarityItem Rarity)
	{
		Item = null;
		Rarity = default;
	}
}
