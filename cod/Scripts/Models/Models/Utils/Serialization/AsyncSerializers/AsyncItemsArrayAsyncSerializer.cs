using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Rpc.Serializer;
using Models.Utils.Serialization.Settings;

namespace Models.Utils.Serialization.AsyncSerializers
{
	public class AsyncItemsArrayAsyncSerializer<T> : IAsyncSerializer<T[]>, ISerializer<T[]>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetArrayItems_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, Unit>> _003C_003Et__builder;

			public T[] array;

			public AsyncItemsArrayAsyncSerializer<T> _003C_003E4__this;

			public IBinaryReadStream stream;

			private int _003Ccount_003E5__2;

			private int _003Ci_003E5__3;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, T[]>> _003C_003Et__builder;

			public AsyncItemsArrayAsyncSerializer<T> _003C_003E4__this;

			public IBinaryReadStream stream;

			private T[] _003Carray_003E5__2;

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

		private readonly IAsyncSerializer<T> _itemSerializer;

		private readonly Action<int, Action> _enqueueAsyncAction;

		private readonly AsyncItemsArrayAsyncSerializerSettings _asyncSettings;

		public AsyncItemsArrayAsyncSerializer(IAsyncSerializer<T> itemSerializer)
		{
		}

		public AsyncItemsArrayAsyncSerializer(IAsyncSerializer<T> itemSerializer, Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref AsyncItemsArrayAsyncSerializerSettings asyncSettings)
		{
		}

		public void Put(T[] value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out T[] value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(AsyncItemsArrayAsyncSerializer<>._003CTryGetAsync_003Ed__7))]
		public IAwaiter<IEither<Unit, T[]>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}

		private IAwaiter<IEither<Unit, T[]>> TryGetArray(IBinaryReadStream stream)
		{
			return null;
		}

		[AsyncStateMachine(typeof(AsyncItemsArrayAsyncSerializer<>._003CTryGetArrayItems_003Ed__9))]
		private IAwaiter<IEither<Unit, Unit>> TryGetArrayItems(IBinaryReadStream stream, T[] array)
		{
			return null;
		}
	}
}
