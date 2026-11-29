using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References;

namespace Game.Shared;

public record SpawnAtTargetBattleCommand(UserTargetBattleDescription Description) : ReviveCommand(null)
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

	public UserTargetBattleDescription Description { get; set; }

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
	public virtual bool Equals(SpawnAtTargetBattleCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SpawnAtTargetBattleCommand(SpawnAtTargetBattleCommand original)
		: base(null)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out UserTargetBattleDescription Description)
	{
		Description = null;
	}
}
