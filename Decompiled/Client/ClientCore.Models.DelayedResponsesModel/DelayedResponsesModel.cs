using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Core.Now;
using Framework.Rpc.Serializer;
using Models.Utils.LinkedQueue;

namespace ClientCore.Models.DelayedResponsesModel;

public class DelayedResponsesModel : IDelayedResponsesModel
{
	private class RequestWithDelayedResponse
	{
		public int Id { get; }

		public long Ts { get; }

		public IDeferred<RawResponse> Deferred { get; }

		public RequestWithDelayedResponse(int id, long ts, IDeferred<RawResponse> deferred)
		{
		}
	}

	private abstract record RawResponse
	{
		public record TimeoutError : RawResponse
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[CompilerGenerated]
			public virtual bool Equals(TimeoutError? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected TimeoutError(TimeoutError original)
			{
			}
		}

		public record ClearError : RawResponse
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[CompilerGenerated]
			public virtual bool Equals(ClearError? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected ClearError(ClearError original)
			{
			}
		}

		public record Result : RawResponse
		{
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public IBinaryReadStream Stream { get; set; }

			public Result(IBinaryReadStream Stream)
			{
			}

			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[CompilerGenerated]
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[CompilerGenerated]
			public virtual bool Equals(Result? other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Result(Result original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out IBinaryReadStream Stream)
			{
				Stream = null;
			}
		}

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		public virtual bool Equals(RawResponse? other)
		{
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitResponse_003Ed__7<T> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncBuilder<DelayedResponse<T>> _003C_003Et__builder;

		public DelayedResponsesModel _003C_003E4__this;

		public int requestId;

		public ISerializer<T> serializer;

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

	private const long _responseTimeout = 4000L;

	private readonly RawResponse _timeout;

	private readonly RawResponse _clear;

	private readonly INow _now;

	private readonly Dictionary<int, RequestWithDelayedResponse> _requests;

	private readonly ILinkedQueue<int> _linkedQueue;

	public DelayedResponsesModel(INow now)
	{
	}

	[AsyncStateMachine(typeof(_003CWaitResponse_003Ed__7<>))]
	public IAwaiter<DelayedResponse<T>> WaitResponse<T>(int requestId, ISerializer<T> serializer)
	{
		return null;
	}

	private IAwaiter<RawResponse> WaitResponse(int requestId)
	{
		return null;
	}

	private DelayedResponse<T> ParseRawResponse<T>(IBinaryReadStream stream, ISerializer<T> serializer)
	{
		return null;
	}

	public void Update()
	{
	}

	public void ResponseReceived(int requestId, IBinaryReadStream stream)
	{
	}

	public void Clear()
	{
	}

	private void Response(RequestWithDelayedResponse requestWithDelayedResponse, RawResponse response)
	{
	}
}
