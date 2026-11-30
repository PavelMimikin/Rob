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
using Models.Utils.Serialization.AsyncSerializers;
using Models.Utils.Serialization.Settings;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsLinkedListLinksDataAsyncSerializer : IAsyncSerializer<PhysicsLinkedListLinksData>, ISerializer<PhysicsLinkedListLinksData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsLinkedListLinksData>> _003C_003Et__builder;

			public IBinaryReadStream stream;

			public PhysicsLinkedListLinksDataAsyncSerializer _003C_003E4__this;

			private IEither<Unit, int[]> _003CgetPrevResult_003E5__2;

			private IEither<Unit, int[]> _003CgetNextResult_003E5__3;

			private int _003Croot_003E5__4;

			private int _003CfreeNodes_003E5__5;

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

		private readonly IAsyncSerializer<int[]> _intArraySerializer;

		public PhysicsLinkedListLinksDataAsyncSerializer()
		{
		}

		public PhysicsLinkedListLinksDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref ArrayAsyncSerializerSettings pointersAsyncSettings)
		{
		}

		public void Put(PhysicsLinkedListLinksData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsLinkedListLinksData value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__5))]
		public IAwaiter<IEither<Unit, PhysicsLinkedListLinksData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
