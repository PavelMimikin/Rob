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
using Models.Physics.Collections.Data;
using Models.Physics.Constraints.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.RegularGrid.Data;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Scene;
using Models.Physics.Serialization.Serializers;
using Models.Physics.Serialization.Settings;
using Models.Physics.Shapes.Data;
using Models.Physics.StaticBodies.Data;
using Models.Physics.StaticShapes.Data;
using Models.Physics.Types;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsDataAsyncSerializer : IAsyncSerializer<PhysicsData>, ISerializer<PhysicsData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__14 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsData>> _003C_003Et__builder;

			public PhysicsDataAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, BVHTreeData> _003CgetBakedStaticTreeResult_003E5__2;

			private IEither<Unit, PhysicsStaticShapesData> _003CgetBakedStaticShapesResult_003E5__3;

			private IEither<Unit, PhysicsLinkedListData<StaticBodyData>> _003CgetBakedStaticBodiesResult_003E5__4;

			private IEither<Unit, BVHTreeData> _003CgetRuntimeStaticTreeResult_003E5__5;

			private IEither<Unit, PhysicsShapesData> _003CgetRuntimeStaticShapesResult_003E5__6;

			private IEither<Unit, PhysicsLinkedListData<RigidBodyData>> _003CgetRuntimeStaticBodiesResult_003E5__7;

			private IEither<Unit, PhysicsRegularGridData> _003CgetRuntimeDynamicRegularGridResult_003E5__8;

			private IEither<Unit, PhysicsShapesData> _003CgetRuntimeDynamicShapesResult_003E5__9;

			private IEither<Unit, PhysicsLinkedListData<RigidBodyData>> _003CgetRuntimeDynamicBodiesResult_003E5__10;

			private IEither<Unit, PhysicsLinkedListData<ConstraintPointersData>> _003CgetConstraintPointersResult_003E5__11;

			private IEither<Unit, PhysicsConstraintsData> _003CgetConstraintsResult_003E5__12;

			private IEither<Unit, PhysicsLinkedListData<PhysicsBodyId>> _003CgetChangedBodiesGroupResult_003E5__13;

			private IEither<Unit, PhysicsLinkedListData<PhysicsBodyId>> _003CgetIslandSourcesBodiesGroupResult_003E5__14;

			private IEither<Unit, PhysicsLinkedListData<PhysicsBodyId>> _003CgetAwakeBodiesGroupResult_003E5__15;

			private IEither<Unit, PhysicsLinkedListData<PhysicsBodyId>> _003CgetTerrainBodiesGroupResult_003E5__16;

			private PhysicsBodyIdType _003CbakedStaticBodyIdType_003E5__17;

			private PhysicsBodyIdType _003CruntimeStaticBodyIdType_003E5__18;

			private PhysicsBodyIdType _003CruntimeDynamicBodyIdType_003E5__19;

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

		private readonly IAsyncSerializer<PhysicsStaticShapesData> _staticShapesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<StaticBodyData>> _staticBodiesSerializer;

		private readonly IAsyncSerializer<PhysicsShapesData> _shapesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<RigidBodyData>> _rigidBodiesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<ConstraintPointersData>> _constraintPointersSerializer;

		private readonly IAsyncSerializer<PhysicsConstraintsData> _constraintsSerializer;

		private readonly IAsyncSerializer<BVHTreeData> _bvhTreeSerializer;

		private readonly IAsyncSerializer<PhysicsRegularGridData> _regularGridSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<PhysicsBodyId>> _bodyIdLinkedListSerializer;

		private readonly PhysicsBodyIdTypeSerializer _bodyIdTypeSerializer;

		public PhysicsDataAsyncSerializer()
		{
		}

		public PhysicsDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsDataSerializationAsyncSettings asyncSettings)
		{
		}

		public void Put(PhysicsData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsData value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__14))]
		public IAwaiter<IEither<Unit, PhysicsData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
