using System;
using System.Runtime.CompilerServices;
using System.Text;
using References.Attributes;

namespace Models.References.Grenade.GrenadeDamage;

[BinarySerializable]
public record GrenadeDamageInterval(float Length, int Damage)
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

	public float Length { get; set; }

	public int Damage { get; set; }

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
	public virtual bool Equals(GrenadeDamageInterval? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected GrenadeDamageInterval(GrenadeDamageInterval original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out float Length, out int Damage)
	{
		Length = default;
		Damage = default;
	}
}
