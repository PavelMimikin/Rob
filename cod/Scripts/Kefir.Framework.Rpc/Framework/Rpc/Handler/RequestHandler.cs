using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Rpc.RequestHeader;

namespace Framework.Rpc.Handler
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class RequestHandler<TDestination, TArguments, TInput, TOutput> : IHandler<TArguments, IAwaiter<IMemoryOwner<byte>>>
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
}
