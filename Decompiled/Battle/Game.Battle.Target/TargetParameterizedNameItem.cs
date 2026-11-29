using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using Models.References.Inventory;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace Game.Battle.Target;

public record TargetParameterizedNameItem(IVariable FirstVariable, IVariable SecondVariable, RarityItem Rarity = RarityItem.NoRare) : TargetName(null)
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

	public IVariable FirstVariable { get; set; }

	public IVariable SecondVariable { get; set; }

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
	public virtual bool Equals(TargetParameterizedNameItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected TargetParameterizedNameItem(TargetParameterizedNameItem original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out IVariable FirstVariable, out IVariable SecondVariable, out RarityItem Rarity)
	{
		FirstVariable = null;
		SecondVariable = null;
		Rarity = default;
	}
}
