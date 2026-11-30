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
using Models.Physics.BVHTree;
using Models.Utils.Serialization.AsyncSerializers;
using Models.Utils.Serialization.Settings;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsBVHTreeDataAsyncSerializer : IAsyncSerializer<BVHTreeData>, ISerializer<BVHTreeData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, BVHTreeData>> _003C_003Et__builder;

			public PhysicsBVHTreeDataAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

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

		private readonly IAsyncSerializer<BVHTreeNode[]> _nodesSerializer;

		public PhysicsBVHTreeDataAsyncSerializer()
		{
		}

		public PhysicsBVHTreeDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref ArrayAsyncSerializerSettings nodesAsyncSettings)
		{
		}

		public void Put(BVHTreeData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out BVHTreeData value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__5))]
		public IAwaiter<IEither<Unit, BVHTreeData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
