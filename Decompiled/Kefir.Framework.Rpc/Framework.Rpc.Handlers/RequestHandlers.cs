using System;
using System.Buffers;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Rpc.Headers;
using Framework.Rpc.RequestHeader;

namespace Framework.Rpc.Handlers;

public class RequestHandlers<TDestination, TArguments> : Handlers<TArguments, IAwaiter<IMemoryOwner<byte>>> where TDestination : notnull where TArguments : notnull
{
	private readonly IPooledBinaryWriteStream _outputStream;

	public RequestHandlers(IHeaders<TDestination> headers)
		: base((byte)0)
	{
	}

	public void Add<TInput, TOutput>(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, IAwaiter<TOutput>> handler) where TInput : notnull where TOutput : notnull
	{
	}

	public void Add<TInput, TOutput>(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, TOutput> handler) where TInput : notnull where TOutput : notnull
	{
	}
}
