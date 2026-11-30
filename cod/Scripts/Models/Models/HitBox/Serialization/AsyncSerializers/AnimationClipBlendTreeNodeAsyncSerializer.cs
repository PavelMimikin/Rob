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
using Models.HitBox.Animation;
using Models.HitBox.BlendTreeNode;
using Models.HitBox.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.HitBox.Serialization.AsyncSerializers
{
	public class AnimationClipBlendTreeNodeAsyncSerializer : IAsyncSerializer<AnimationClipBlendTreeNode>, ISerializer<AnimationClipBlendTreeNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, AnimationClipBlendTreeNode>> _003C_003Et__builder;

			public AnimationClipBlendTreeNodeAsyncSerializer _003C_003E4__this;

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

		private readonly IAsyncSerializer<AnimationClip> _animationClipSerializer;

		public AnimationClipBlendTreeNodeAsyncSerializer()
		{
		}

		public AnimationClipBlendTreeNodeAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
		}

		public void Put(AnimationClipBlendTreeNode value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out AnimationClipBlendTreeNode value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__5))]
		public IAwaiter<IEither<Unit, AnimationClipBlendTreeNode>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
