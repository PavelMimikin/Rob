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
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.StaticShapes.Data;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Physics.Serialization.AsyncSerializers
{
	public class PhysicsStaticShapesDataAsyncSerializer : IAsyncSerializer<PhysicsStaticShapesData>, ISerializer<PhysicsStaticShapesData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsStaticShapesData>> _003C_003Et__builder;

			public PhysicsStaticShapesDataAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, PhysicsLinkedListData<StaticBoxShapeData>> _003CgetBoxesResult_003E5__2;

			private IEither<Unit, PhysicsLinkedListData<StaticTriangleShapeData>> _003CgetTrianglesResult_003E5__3;

			private IEither<Unit, PhysicsLinkedListData<StaticCapsuleShapeData>> _003CgetCapsulesResult_003E5__4;

			private IEither<Unit, PhysicsLinkedListData<StaticHullShapeData>> _003CgetHullsResult_003E5__5;

			private IEither<Unit, PhysicsLinkedListData<HullShapeData>> _003CgetHullDataResult_003E5__6;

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

		private readonly IAsyncSerializer<PhysicsLinkedListData<StaticBoxShapeData>> _boxesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<StaticTriangleShapeData>> _trianglesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<StaticCapsuleShapeData>> _capsulesSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<StaticHullShapeData>> _hullsSerializer;

		private readonly IAsyncSerializer<PhysicsLinkedListData<HullShapeData>> _hullDataSerializer;

		public PhysicsStaticShapesDataAsyncSerializer()
		{
		}

		public PhysicsStaticShapesDataAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref PhysicsStaticShapesDataAsyncSettings asyncSettings)
		{
		}

		public void Put(PhysicsStaticShapesData value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out PhysicsStaticShapesData value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__9))]
		public IAwaiter<IEither<Unit, PhysicsStaticShapesData>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
