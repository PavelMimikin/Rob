using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Framework.Core.BinaryStream;
using Framework.Rpc.Handler;

namespace Framework.Rpc.Handlers;

public abstract class Handlers<TArguments, TResult> : IHandlers<TArguments, TResult>, IEnumerable where TArguments : notnull where TResult : notnull
{
	protected readonly IHandler<TArguments, TResult>[] _handlers;

	protected Handlers(byte count)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public TResult Handle(IBinaryReadStream inputStream, TArguments arguments)
	{
		return default;
	}

	private bool TryGetHandler(byte index, [MaybeNullWhen(false)] out IHandler<TArguments, TResult> item)
	{
		item = null;
		return false;
	}
}
