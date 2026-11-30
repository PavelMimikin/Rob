using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.BinaryStream;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Rpc.Serializer;

namespace Models.Utils.Serialization.AsyncSerializers
{
	public class KeyValuePairAsyncSerializer<TKey, TValue> : IAsyncSerializer<KeyValuePair<TKey, TValue>>, ISerializer<KeyValuePair<TKey, TValue>>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, KeyValuePair<TKey, TValue>>> _003C_003Et__builder;

			public KeyValuePairAsyncSerializer<TKey, TValue> _003C_003E4__this;

			public IBinaryReadStream stream;

			private TKey _003CitemKey_003E5__2;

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

		private readonly ISerializer<TKey> _keySerializer;

		private readonly IAsyncSerializer<TValue> _valueAsyncSerializer;

		public KeyValuePairAsyncSerializer(ISerializer<TKey> keySerializer, IAsyncSerializer<TValue> valueAsyncSerializer)
		{
		}

		public void Put(KeyValuePair<TKey, TValue> value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out KeyValuePair<TKey, TValue> value)
		{
			value = default(KeyValuePair<TKey, TValue>);
			return false;
		}

		[AsyncStateMachine(typeof(KeyValuePairAsyncSerializer<, >._003CTryGetAsync_003Ed__5))]
		public IAwaiter<IEither<Unit, KeyValuePair<TKey, TValue>>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
