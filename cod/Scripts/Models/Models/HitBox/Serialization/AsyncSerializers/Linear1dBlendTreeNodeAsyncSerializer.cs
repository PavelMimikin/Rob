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
	public class Linear1dBlendTreeNodeAsyncSerializer : IAsyncSerializer<Linear1dBlendTreeNode>, ISerializer<Linear1dBlendTreeNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, Linear1dBlendTreeNode>> _003C_003Et__builder;

			public Linear1dBlendTreeNodeAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, IBlendTreeNode[]> _003CgetNodesResult_003E5__2;

			private IEither<Unit, float[]> _003CgetWeightsResult_003E5__3;

			private IEither<Unit, float[]> _003CgetIntervalInvLengthsResult_003E5__4;

			private int _003Carg0_003E5__5;

			private float _003Carg0MinValue_003E5__6;

			private float _003Carg0MaxValue_003E5__7;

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

		public Linear1dBlendTreeNodeAsyncSerializer()
		{
		}

		public Linear1dBlendTreeNodeAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
		}

		public void Put(Linear1dBlendTreeNode value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out Linear1dBlendTreeNode value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__6))]
		public IAwaiter<IEither<Unit, Linear1dBlendTreeNode>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
