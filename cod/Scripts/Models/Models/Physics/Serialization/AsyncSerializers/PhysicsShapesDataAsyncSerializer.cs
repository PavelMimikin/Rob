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
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Compound;
using Models.Physics.Shapes.Data.Hull;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsShapesDataAsyncSerializer : IAsyncSerializer<PhysicsShapesData>, ISerializer<PhysicsShapesData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsShapesData>> _003C_003Et__builder;

			public PhysicsShapesDataAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, PhysicsShapeLinkedListData<PlayerShapeData>> _003CgetPlayersResult_003E5__2;

			private IEither<Unit, PhysicsShapeLinkedListData<SphereShapeData>> _003CgetSpheresResult_003E5__3;

			private IEither<Unit, PhysicsShapeLinkedListData<BoxShapeData>> _003CgetBoxesResult_003E5__4;

			private IEither<Unit, PhysicsShapeLinkedListData<RoundedBoxShapeData>> _003CgetRoundedBoxesResult_003E5__5;

			private IEither<Unit, PhysicsLinkedListData<TriangleShapeData>> _003CgetTrianglesResult_003E5__6;

			private IEither<Unit, PhysicsShapeLinkedListData<CapsuleShapeData>> _003CgetCapsulesResult_003E5__7;

			private IEither<Unit, PhysicsShapeLinkedListData<RuntimeHullShapeData>> _003CgetHullsResult_003E5__8;

			private IEither<Unit, PhysicsLinkedListData<TerrainShapeData>> _003CgetTerrainsResult_003E5__9;

			private IEither<Unit, PhysicsLinkedListData<CompoundShapeData>> _003CgetCompoundsResult_003E5__10;

			private IEither<Unit, PhysicsLinkedListData<HullShapeData>> _003CgetHullDataResult_003E5__11;

			private IEither<Unit, PhysicsLinkedListData<PhysicsShapeLocalTransformData>> _003CgetLocalTransformsResult_003E5__12;

			private IEither<Unit, PhysicsLinkedListData<PhysicsShapeCompoundItemData>> _003CgetCompoundItemsResult_003E5__13;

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

		private readonly IAsyncSerializer<PhysicsShapeLinkedListData<PlayerShapeData>> _playersSerializer;

		private readonly IAsyncSerializer<PhysicsShapeLinkedListData<SphereShapeData>> _spheresSerializer;

		private readonly IAsyncSerializer<PhysicsShapeLinkedListData<BoxShapeData>> _boxesSerializer;

		private readonly IAsyncSerializer<PhysicsShapeLinkedListData<RoundedBoxShapeData>> _roundedBoxesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<TriangleShapeData>> _trianglesSerializer;

		private readonly IAsyncSerializer<PhysicsShapeLinkedListData<CapsuleShapeData>> _capsulesSerializer;

		private readonly IAsyncSerializer<PhysicsShapeLinkedListData<RuntimeHullShapeData>> _hullsSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<TerrainShapeData>> _terrainsSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<CompoundShapeData>> _compoundsSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<HullShapeData>> _hullDataSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<PhysicsShapeLocalTransformData>> _localTransformsSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<PhysicsShapeCompoundItemData>> _compoundItemsSerializer;

		public PhysicsShapesDataAsyncSerializer()
		{
		}

		public PhysicsShapesDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsShapesDataAsyncSettings asyncSettings)
		{
		}

		public void Put(PhysicsShapesData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsShapesData value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__16))]
		public IAwaiter<IEither<Unit, PhysicsShapesData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
