using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.Interact;

namespace Models.References.WindowBlinds;

public record LocationWindowBlindsDescription(int EntityId, Vector3 InteractPoint, InteractDescription InteractDescription)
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

	public int EntityId { get; set; }

	public Vector3 InteractPoint { get; set; }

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
	public virtual bool Equals(LocationWindowBlindsDescription? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LocationWindowBlindsDescription(LocationWindowBlindsDescription original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int EntityId, out Vector3 InteractPoint, out InteractDescription InteractDescription)
	{
		EntityId = default;
		InteractPoint = default;
		InteractDescription = null;
	}
}
