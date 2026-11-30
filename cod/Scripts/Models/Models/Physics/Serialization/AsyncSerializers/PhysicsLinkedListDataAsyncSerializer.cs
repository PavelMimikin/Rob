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
using Models.Physics.Collections.Data;
using Models.Physics.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsLinkedListDataAsyncSerializer<T> : IAsyncSerializer<PhysicsLinkedListData<T>>, ISerializer<PhysicsLinkedListData<T>> where T : struct
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsLinkedListData<T>>> _003C_003Et__builder;

			public PhysicsLinkedListDataAsyncSerializer<T> _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, T[]> _003CgetNodesResult_003E5__2;

			private IEither<Unit, PhysicsLinkedListLinksData> _003CgetLinksResult_003E5__3;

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

		private readonly IAsyncSerializer<T[]> _nodesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListLinksData> _linksSerializer;

		public PhysicsLinkedListDataAsyncSerializer(ISerializer<T> itemSerializer)
		{
		}

		public PhysicsLinkedListDataAsyncSerializer(ISerializer<T> itemSerializer, Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsLinkedListDataAsyncSettings asyncSettings)
		{
		}

		public PhysicsLinkedListDataAsyncSerializer(IAsyncSerializer<T> itemSerializer, Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsAsyncItemsLinkedListDataAsyncSettings asyncSettings)
		{
		}

		public void Put(PhysicsLinkedListData<T> value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsLinkedListData<T> value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(PhysicsLinkedListDataAsyncSerializer<>._003CTryGetAsync_003Ed__7))]
		public IAwaiter<IEither<Unit, PhysicsLinkedListData<T>>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
