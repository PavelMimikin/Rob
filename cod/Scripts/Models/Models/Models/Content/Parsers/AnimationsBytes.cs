using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Rpc.Serializer;
using Models.HitBox.Animation;
using Models.HitBox.Serialization.Settings;
using Models.Utils.Serialization.AsyncSerializers;

namespace Models.Models.Content.Parsers
{
	public static class AnimationsBytes
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryParseAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, Dictionary<int, AnimationBlendTree>>> _003C_003Et__builder;

			public byte[] bytes;

			public Action<int, Action> enqueueAsyncAction;

			public BlendTreeNodeAsyncSerializerSettings asyncSettings;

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

		public static readonly ContentDelegates.TryParse<Dictionary<int, AnimationBlendTree>> TryParseDelegate;

		public static bool TryParse(byte[] bytes, out Dictionary<int, AnimationBlendTree> animations)
		{
			animations = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryParseAsync_003Ed__2))]
		public static IAwaiter<IEither<Unit, Dictionary<int, AnimationBlendTree>>> TryParseAsync(Action<int, Action> enqueueAsyncAction, byte[] bytes, BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
			return null;
		}

		public static byte[] ToByteArray(Dictionary<int, AnimationBlendTree> animations)
		{
			return null;
		}

		private static ISerializer<KeyValuePair<int, AnimationBlendTree>[]> BuildAnimationsSerializer()
		{
			return null;
		}

		private static IAsyncSerializer<KeyValuePair<int, AnimationBlendTree>[]> BuildAnimationsAsyncSerializer(Action<int, Action> enqueueAsyncAction, BlendTreeNodeAsyncSerializerSettings asyncSettings)
		{
			return null;
		}
	}
}
