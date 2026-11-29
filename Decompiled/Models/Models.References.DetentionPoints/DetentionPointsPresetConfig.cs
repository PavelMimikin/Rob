using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Models.References.DetentionPoints;

public record DetentionPointsPresetConfig(int MaxAmount)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public int MaxAmount { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(DetentionPointsPresetConfig? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected DetentionPointsPresetConfig(DetentionPointsPresetConfig original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int MaxAmount)
	{
		MaxAmount = default;
	}
}
