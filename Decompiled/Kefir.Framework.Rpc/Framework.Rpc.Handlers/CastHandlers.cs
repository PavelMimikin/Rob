using System;
using Framework.Core.Unit;
using Framework.Rpc.CastHeader;
using Framework.Rpc.Headers;

namespace Framework.Rpc.Handlers;

public class CastHandlers<TDestination, TArguments> : Handlers<TArguments, Unit> where TDestination : notnull where TArguments : notnull
{
	public CastHandlers(IHeaders<TDestination> headers)
		: base((byte)0)
	{
	}

	public void Add<TInput>(CastHeader<TDestination, TInput> header, Action<TArguments, TInput> handler) where TInput : notnull
	{
	}
}
