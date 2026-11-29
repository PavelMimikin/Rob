using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Rpc.Serializer;

namespace Framework.Rpc.RequestHeader;

public record RequestHeader<TDestination, TInput, TOutput>(byte Index, ISerializer<TInput> Input, ISerializer<TOutput> Output) where TDestination : notnull where TInput : notnull where TOutput : notnull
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

	public ISerializer<TInput> Input { get; set; }

	public ISerializer<TOutput> Output { get; set; }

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
	public virtual bool Equals(RequestHeader<TDestination, TInput, TOutput>? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected RequestHeader(RequestHeader<TDestination, TInput, TOutput> original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out byte Index, out ISerializer<TInput> Input, out ISerializer<TOutput> Output)
	{
		Index = default;
		Input = null;
		Output = null;
	}
}
