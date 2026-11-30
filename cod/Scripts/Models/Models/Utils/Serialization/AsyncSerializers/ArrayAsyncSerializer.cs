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
	public class ArrayAsyncSerializer<T> : IAsyncSerializer<T[]>, ISerializer<T[]>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetArrayItems_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, Unit>> _003C_003Et__builder;

			public ArrayAsyncSerializer<T> _003C_003E4__this;

			public T[] array;

			public IBinaryReadStream stream;

			private int _003CchunkSize_003E5__2;

			private int _003CchunkWeight_003E5__3;

			private int _003Ccount_003E5__4;

			private int _003CchunksCount_003E5__5;

			private int _003CchunkIndex_003E5__6;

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

			public ArrayAsyncSerializer<T> _003C_003E4__this;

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

		private readonly ISerializer<T> _itemSerializer;

		private readonly Action<int, Action> _enqueueAsyncAction;

		private readonly ArrayAsyncSerializerSettings _asyncSettings;

		public ArrayAsyncSerializer(ISerializer<T> itemSerializer)
		{
		}

		public ArrayAsyncSerializer(ISerializer<T> itemSerializer, Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref ArrayAsyncSerializerSettings asyncSettings)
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

		[AsyncStateMachine(typeof(ArrayAsyncSerializer<>._003CTryGetAsync_003Ed__7))]
		public IAwaiter<IEither<Unit, T[]>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}

		private IAwaiter<IEither<Unit, T[]>> TryGetArray(IBinaryReadStream stream)
		{
			return null;
		}

		[AsyncStateMachine(typeof(ArrayAsyncSerializer<>._003CTryGetArrayItems_003Ed__9))]
		private IAwaiter<IEither<Unit, Unit>> TryGetArrayItems(IBinaryReadStream stream, T[] array)
		{
			return null;
		}

		private IAwaiter<IEither<Unit, Unit>> TryGetArrayItemsChunk(IBinaryReadStream stream, T[] array, int startIndex, int endIndex, int weight)
		{
			return null;
		}
	}
}
