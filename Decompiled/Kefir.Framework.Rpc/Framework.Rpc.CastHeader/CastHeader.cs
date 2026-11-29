using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.CastHeader;

public record CastHeader<TDestination, TInput>(byte Index, ISerializer<TInput> Serializer) where TDestination : notnull where TInput : notnull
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

	public byte Index { get; set; }

	public ISerializer<TInput> Serializer { get; set; }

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
	public virtual bool Equals(CastHeader<TDestination, TInput>? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CastHeader(CastHeader<TDestination, TInput> original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out byte Index, out ISerializer<TInput> Serializer)
	{
		Index = default;
		Serializer = null;
	}
}
