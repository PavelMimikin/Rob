using System;
using Framework.Core.BinaryStream;
using Framework.Core.Unit;
using Framework.Rpc.CastHeader;

namespace Framework.Rpc.Handler;

public class CastHandler<TDestination, TArguments, TInput> : IHandler<TArguments, Unit> where TDestination : notnull where TArguments : notnull where TInput : notnull
{
	private readonly CastHeader<TDestination, TInput> _header;

	private readonly Action<TArguments, TInput> _handler;

	public CastHandler(CastHeader<TDestination, TInput> header, Action<TArguments, TInput> handler)
	{
	}

	public Unit Handle(IBinaryReadStream inputStream, TArguments arguments)
	{
		return default;
	}
}
