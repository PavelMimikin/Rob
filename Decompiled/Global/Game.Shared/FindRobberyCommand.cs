using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Location;

namespace Game.Shared;

public record FindRobberyCommand(LocationDescription Description) : INetworkCommand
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

	public LocationDescription Description { get; set; }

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
	public virtual bool Equals(FindRobberyCommand? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected FindRobberyCommand(FindRobberyCommand original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out LocationDescription Description)
	{
		Description = null;
	}
}
