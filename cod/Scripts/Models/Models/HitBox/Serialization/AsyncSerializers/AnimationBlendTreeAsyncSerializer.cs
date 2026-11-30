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
using Models.HitBox.Arg;
using Models.HitBox.BlendTreeNode;
using Models.HitBox.MotionTime;
using Models.HitBox.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.HitBox.Serialization.AsyncSerializers
{
	public class AnimationBlendTreeAsyncSerializer : IAsyncSerializer<AnimationBlendTree>, ISerializer<AnimationBlendTree>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, AnimationBlendTree>> _003C_003Et__builder;

			public AnimationBlendTreeAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, IBlendTreeNode> _003CgetNodeResult_003E5__2;

			private IEither<Unit, BlendTreeArg[]> _003CgetArgsResult_003E5__3;

			private BlendTreeMotionTime _003CmotionTime_003E5__4;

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

		private readonly IAsyncSerializer<IBlendTreeNode> _nodeSerializer;

		private readonly ISerializer<BlendTreeMotionTime> _motionTimeSerializer;

		private readonly ArrayAsyncSerializer<BlendTreeArg> _argsSerializer;

		public AnimationBlendTreeAsyncSerializer()
		{
		}

		public AnimationBlendTreeAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
		}

		public void Put(AnimationBlendTree value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out AnimationBlendTree value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__7))]
		public IAwaiter<IEither<Unit, AnimationBlendTree>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
