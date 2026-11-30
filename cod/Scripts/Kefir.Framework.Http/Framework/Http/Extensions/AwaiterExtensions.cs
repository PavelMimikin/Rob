using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization.Metadata;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.HttpTransport;
using Framework.Http.Protocol;

namespace Framework.Http.Extensions
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class AwaiterExtensions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAwait_003Ed__0<TError, TResponse> : IAsyncStateMachine where TError : class
		{
			public int _003C_003E1__state;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 0, 1, 1, 0 })]
			public AsyncBuilder<IEither<ProtocolError<TError>, TResponse>> _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1 })]
			public IAwaiter<IEither<string, HttpResponse>> awaiter;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
			public JsonTypeInfo<TError> errorTypeInfo;

			public int errorStatusCode;

			[System.Runtime.CompilerServices.Nullable(0)]
			public JsonTypeInfo<TResponse> responseTypeInfo;

			[System.Runtime.CompilerServices.Nullable(0)]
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
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAwaitUnit_003Ed__1<TError> : IAsyncStateMachine where TError : class
		{
			public int _003C_003E1__state;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 0, 1, 1 })]
			public AsyncBuilder<IEither<ProtocolError<TError>, Unit>> _003C_003Et__builder;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1, 1, 1 })]
			public IAwaiter<IEither<string, HttpResponse>> awaiter;

			[System.Runtime.CompilerServices.Nullable(new byte[] { 0, 1 })]
			public JsonTypeInfo<TError> errorTypeInfo;

			public int errorStatusCode;

			[System.Runtime.CompilerServices.Nullable(0)]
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
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(_003CAwait_003Ed__0<, >))]
		public static IAwaiter<IEither<ProtocolError<TError>, TResponse>> Await<TError, TResponse>(this IAwaiter<IEither<string, HttpResponse>> awaiter, JsonTypeInfo<TResponse> responseTypeInfo, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) where TError : class
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CAwaitUnit_003Ed__1<>))]
		public static IAwaiter<IEither<ProtocolError<TError>, Unit>> AwaitUnit<TError>(this IAwaiter<IEither<string, HttpResponse>> awaiter, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) where TError : class
		{
			return null;
		}

		private static string GetString(byte[] data)
		{
			return null;
		}

		private static ProtocolError<TError> MapError<TError>(int statusCode, byte[] data, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) where TError : class
		{
			return null;
		}

		private static bool TryDeserialize<T>(byte[] data, JsonTypeInfo<T> jsonTypeInfo, [MaybeNullWhen(false)] out T result)
		{
			result = default(T);
			return false;
		}
	}
}
