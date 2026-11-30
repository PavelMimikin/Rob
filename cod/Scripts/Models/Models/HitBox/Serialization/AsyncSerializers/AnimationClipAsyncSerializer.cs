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
using Models.HitBox.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.HitBox.Serialization.AsyncSerializers
{
	public class AnimationClipAsyncSerializer : IAsyncSerializer<AnimationClip>, ISerializer<AnimationClip>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryGetAsync_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, AnimationClip>> _003C_003Et__builder;

			public AnimationClipAsyncSerializer _003C_003E4__this;

			public IBinaryReadStream stream;

			private IEither<Unit, AnimationClipFrame[]> _003CgetFramesResult_003E5__2;

			private IEither<Unit, float[]> _003CgetNormalizedTimeResult_003E5__3;

			private IEither<Unit, float[]> _003CgetIntervalInvLengthsResult_003E5__4;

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

		private readonly IAsyncSerializer<AnimationClipFrame[]> _framesSerializer;

		private readonly IAsyncSerializer<float[]> _floatArraySerializer;

		public AnimationClipAsyncSerializer()
		{
		}

		public AnimationClipAsyncSerializer(Action<int, Action> enqueueAsyncAction, [In][IsReadOnly] ref BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
		}

		public void Put(AnimationClip value, IBinaryWriteStream stream)
		{
		}

		public bool TryGet(IBinaryReadStream stream, out AnimationClip value)
		{
			value = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryGetAsync_003Ed__6))]
		public IAwaiter<IEither<Unit, AnimationClip>> TryGetAsync(IBinaryReadStream stream)
		{
			return null;
		}
	}
}
