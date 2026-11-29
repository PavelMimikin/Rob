using System;
using System.Buffers;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Rpc.RequestHeader;

namespace Framework.Rpc.Handler;

public class RequestHandler<TDestination, TArguments, TInput, TOutput> : IHandler<TArguments, IAwaiter<IMemoryOwner<byte>>> where TDestination : notnull where TArguments : notnull where TInput : notnull where TOutput : notnull
{
	private readonly RequestHeader<TDestination, TInput, TOutput> _header;

	private readonly Func<TArguments, TInput, TOutput> _handler;

	private readonly IPooledBinaryWriteStream _outputStream;

	public RequestHandler(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, TOutput> handler, IPooledBinaryWriteStream outputStream)
	{
	}

	public IAwaiter<IMemoryOwner<byte>> Handle(IBinaryReadStream inputStream, TArguments arguments)
	{
		return null;
	}
}
