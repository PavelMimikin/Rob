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
using Models.HitBox.BlendTreeNode;
using Models.HitBox.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.HitBox.Serialization.AsyncSerializers
{
	public class Cartesian2dBlendTreeNodeAsyncSerializer : IAsyncSerializer<Cartesian2dBlendTreeNode>, ISerializer<Cartesian2dBlendTreeNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, Cartesian2dBlendTreeNode>> _003C_003Et__builder;

			public Cartesian2dBlendTreeNodeAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, IBlendTreeNode[]> _003CgetNodesResult_003E5__2;

			private IEither<Unit, float[]> _003CgetPointsResult_003E5__3;

			private IEither<Unit, float[]> _003CgetOffsetsDataResult_003E5__4;

			private int _003Carg0_003E5__5;

			private float _003Carg0MinValue_003E5__6;

			private float _003Carg0MaxValue_003E5__7;

			private int _003Carg1_003E5__8;

			private float _003Carg1MinValue_003E5__9;

			private float _003Carg1MaxValue_003E5__10;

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

		private readonly IAsyncSerializer<IBlendTreeNode[]> _nodesSerializer;

		private readonly IAsyncSerializer<float[]> _floatArraySerializer;

		public Cartesian2dBlendTreeNodeAsyncSerializer()
		{
		}

		public Cartesian2dBlendTreeNodeAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
		}

		public void Put(Cartesian2dBlendTreeNode value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out Cartesian2dBlendTreeNode value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__6))]
		public IAwaiter<IEither<Unit, Cartesian2dBlendTreeNode>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
