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
using Models.Physics.Shapes.Data.Hull;
using Models.References.Colliders.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.References.Colliders.Serialization.AsyncSerializers
{
	public class CollidersDescriptionAsyncSerializer : IAsyncSerializer<CollidersDescription>, ISerializer<CollidersDescription>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, CollidersDescription>> _003C_003Et__builder;

			public CollidersDescriptionAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, BoxColliderDescription[]> _003CgetBoxesResult_003E5__2;

			private IEither<Unit, TriangleColliderDescription[]> _003CgetTrianglesResult_003E5__3;

			private IEither<Unit, CapsuleColliderDescription[]> _003CgetCapsulesResult_003E5__4;

			private IEither<Unit, HullColliderDescription[]> _003CgetHullsResult_003E5__5;

			private IEither<Unit, HullShapeData[]> _003CgetHullDataResult_003E5__6;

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

		private static readonly ISerializer<BoxColliderDescription> _boxSerializer;

		private static readonly ISerializer<TriangleColliderDescription> _triangleSerializer;

		private static readonly ISerializer<CapsuleColliderDescription> _capsuleSerializer;

		private static readonly ISerializer<HullColliderDescription> _hullSerializer;

		private static readonly ISerializer<HullShapeData> _hullDataItemSerializer;

		private readonly IAsyncSerializer<BoxColliderDescription[]> _boxesSerializer;

		private readonly IAsyncSerializer<TriangleColliderDescription[]> _trianglesSerializer;

		private readonly IAsyncSerializer<CapsuleColliderDescription[]> _capsulesSerializer;

		private readonly IAsyncSerializer<HullColliderDescription[]> _hullsSerializer;

		private readonly IAsyncSerializer<HullShapeData[]> _hullDataSerializer;

		public CollidersDescriptionAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref CollidersDescriptionAsyncSettings asyncSettings)
		{
		}

		public void Put(CollidersDescription value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out CollidersDescription value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__13))]
		public IAwaiter<IEither<Unit, CollidersDescription>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
