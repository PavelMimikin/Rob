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
using Models.Physics.RegularGrid.Data;
using Models.Physics.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsRegularGridDataAsyncSerializer : IAsyncSerializer<PhysicsRegularGridData>, ISerializer<PhysicsRegularGridData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsRegularGridData>> _003C_003Et__builder;

			public IBinaryReadStream stream;

			public PhysicsRegularGridDataAsyncSerializer _003C_003E4__this;

			private IEither<Unit, PhysicsRegularGridNodeData[]> _003CgetNodesResult_003E5__2;

			private IEither<Unit, PhysicsLinkedListData<PhysicsRegularGridItemData>> _003CgetItemsResult_003E5__3;

			private IEither<Unit, PhysicsLinkedListData<PhysicsRegularGridLinkData>> _003CgetLinksResult_003E5__4;

			private int _003CnodesCountX_003E5__5;

			private int _003CnodesCountY_003E5__6;

			private int _003CnodesCountZ_003E5__7;

			private float _003CstartX_003E5__8;

			private float _003CstartY_003E5__9;

			private float _003CstartZ_003E5__10;

			private float _003CnodeSize_003E5__11;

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

		private readonly IAsyncSerializer<PhysicsRegularGridNodeData[]> _nodesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<PhysicsRegularGridItemData>> _itemsSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<PhysicsRegularGridLinkData>> _linksSerializer;

		public PhysicsRegularGridDataAsyncSerializer()
		{
		}

		public PhysicsRegularGridDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsRegularGridDataAsyncSettings asyncSettings)
		{
		}

		public void Put(PhysicsRegularGridData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsRegularGridData value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__7))]
		public IAwaiter<IEither<Unit, PhysicsRegularGridData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
