using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Interact;

namespace Models.References.Door;

public record LocationBuilderDoorDescription(LocationDoorBaseDescription BaseDescription, InteractDescription InteractDescription)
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

	public LocationDoorBaseDescription BaseDescription { get; set; }

	public InteractDescription InteractDescription { get; set; }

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
	public virtual bool Equals(LocationBuilderDoorDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationBuilderDoorDescription(LocationBuilderDoorDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out LocationDoorBaseDescription BaseDescription, out InteractDescription InteractDescription)
	{
		BaseDescription = null;
		InteractDescription = null;
	}
}
