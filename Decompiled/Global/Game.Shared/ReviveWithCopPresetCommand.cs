using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Cop;

namespace Game.Shared;

public record ReviveWithCopPresetCommand(CopPresetDescription CopPreset) : ReviveCommand(null)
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

	public CopPresetDescription CopPreset { get; set; }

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
	public virtual bool Equals(ReviveWithCopPresetCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ReviveWithCopPresetCommand(ReviveWithCopPresetCommand original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out CopPresetDescription CopPreset)
	{
		CopPreset = null;
	}
}
