using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Rpc.Headers;
using Framework.Rpc.RequestHeader;

namespace Framework.Rpc.Handlers
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1 })]
	public class RequestHandlers<TDestination, TArguments> : Handlers<TArguments, IAwaiter<IMemoryOwner<byte>>>
	{
		private readonly IPooledBinaryWriteStream _outputStream;

		public RequestHandlers(IHeaders<TDestination> headers)
			: base((byte)0)
		{
		}

		public void Add<TInput, TOutput>(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, IAwaiter<TOutput>> handler)
		{
		}

		public void Add<TInput, TOutput>(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, TOutput> handler)
		{
		}
	}
}
