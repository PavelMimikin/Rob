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
using Models.Physics.Constraints.Data;
using Models.Physics.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsConstraintsDataAsyncSerializer : IAsyncSerializer<PhysicsConstraintsData>, ISerializer<PhysicsConstraintsData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsConstraintsData>> _003C_003Et__builder;

			public PhysicsConstraintsDataAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, PhysicsLinkedListData<DistanceNormalConstraintData>> _003CgetDistanceNormalConstraintsResult_003E5__2;

			private IEither<Unit, PhysicsLinkedListData<LinearVelocityLimitationConstraintData>> _003CgetLinearVelocityLimitationConstraintsResult_003E5__3;

			private IEither<Unit, PhysicsLinkedListData<StaticContactConstraintData>> _003CgetStaticContactConstraintsResult_003E5__4;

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

		private readonly IAsyncSerializer<PhysicsLinkedListData<DistanceNormalConstraintData>> _distanceNormalConstraintsSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<LinearVelocityLimitationConstraintData>> _linearVelocityLimitationConstraintDataSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<StaticContactConstraintData>> _staticContactConstraintsSerializer;

		public PhysicsConstraintsDataAsyncSerializer()
		{
		}

		public PhysicsConstraintsDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsConstraintsDataAsyncSettings asyncSettings)
		{
		}

		public void Put(PhysicsConstraintsData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsConstraintsData value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__7))]
		public IAwaiter<IEither<Unit, PhysicsConstraintsData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
