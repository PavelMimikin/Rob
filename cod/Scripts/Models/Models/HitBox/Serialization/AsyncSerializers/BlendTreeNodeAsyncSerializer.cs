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
	public class BlendTreeNodeAsyncSerializer : IAsyncSerializer<IBlendTreeNode>, ISerializer<IBlendTreeNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, IBlendTreeNode>> _003C_003Et__builder;

			public IBinaryReadStream stream;

			public BlendTreeNodeAsyncSerializer _003C_003E4__this;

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

		private readonly Action<int, Action> _enqueueAsyncAction;

		private readonly BlendTreeNodeAsyncSerializerSettings _asyncSettings;

		public BlendTreeNodeAsyncSerializer()
		{
		}

		public BlendTreeNodeAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
		}

		public void Put(IBlendTreeNode value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out IBlendTreeNode value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__6))]
		public IAwaiter<IEither<Unit, IBlendTreeNode>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
