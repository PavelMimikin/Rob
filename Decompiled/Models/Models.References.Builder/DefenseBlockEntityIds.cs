using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Builder;

[BinarySerializable]
public record DefenseBlockEntityIds(int PublicModelEntityId, int PrivateModelEntityId)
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

	public int PublicModelEntityId { get; set; }

	public int PrivateModelEntityId { get; set; }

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
	public virtual bool Equals(DefenseBlockEntityIds? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected DefenseBlockEntityIds(DefenseBlockEntityIds original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out int PublicModelEntityId, out int PrivateModelEntityId)
	{
		PublicModelEntityId = default;
		PrivateModelEntityId = default;
	}
}
