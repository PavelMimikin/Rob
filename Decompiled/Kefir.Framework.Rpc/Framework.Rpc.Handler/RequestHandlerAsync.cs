using System;
using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Rpc.RequestHeader;

namespace Framework.Rpc.Handler;

public class RequestHandlerAsync<TDestination, TArguments, TInput, TOutput> : IHandler<TArguments, IAwaiter<IMemoryOwner<byte>>> where TDestination : notnull where TArguments : notnull where TInput : notnull where TOutput : notnull
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandle_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncBuilder<IMemoryOwner<byte>> _003C_003Et__builder;

		public RequestHandlerAsync<TDestination, TArguments, TInput, TOutput> _003C_003E4__this;

		public IBinaryReadStream inputStream;

		public TArguments arguments;

		private object _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly RequestHeader<TDestination, TInput, TOutput> _header;

	private readonly Func<TArguments, TInput, IAwaiter<TOutput>> _handler;

	private readonly IPooledBinaryWriteStream _outputStream;

	public RequestHandlerAsync(RequestHeader<TDestination, TInput, TOutput> header, Func<TArguments, TInput, IAwaiter<TOutput>> handler, IPooledBinaryWriteStream outputStream)
	{
	}

	[AsyncStateMachine(typeof(RequestHandlerAsync<, , , >._003CHandle_003Ed__4))]
	public IAwaiter<IMemoryOwner<byte>> Handle(IBinaryReadStream inputStream, TArguments arguments)
	{
		return null;
	}
}
