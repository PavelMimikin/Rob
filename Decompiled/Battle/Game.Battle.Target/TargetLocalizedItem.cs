using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

public record TargetLocalizedItem(LocalizedString Item) : TargetName(null)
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

	public LocalizedString Item { get; set; }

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
	public virtual bool Equals(TargetLocalizedItem? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected TargetLocalizedItem(TargetLocalizedItem original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString Item)
	{
		Item = null;
	}
}
