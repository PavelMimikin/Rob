using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Models.Physics.Scene;
using Models.Physics.Serialization.Settings;

namespace Models.Models.Content.Parsers
{
	public static class LocationStaticGeometryBytes
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTryParseAsync_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<Unit, PhysicsData>> _003C_003Et__builder;

			public byte[] bytes;

			public Action<int, Action> enqueueAsyncAction;

			public PhysicsDataSerializationAsyncSettings asyncSettings;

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

		public static readonly ContentDelegates.TryParse<PhysicsData> TryParseDelegate;

		public static bool TryParse(byte[] bytes, out PhysicsData physicsData)
		{
			physicsData = null;
			return false;
		}

		[AsyncStateMachine(typeof(_003CTryParseAsync_003Ed__2))]
		public static IAwaiter<IEither<Unit, PhysicsData>> TryParseAsync(Action<int, Action> enqueueAsyncAction, byte[] bytes, PhysicsDataSerializationAsyncSettings asyncSettings)
		{
			return null;
		}

		public static byte[] ToByteArray(PhysicsData physicsData)
		{
			return null;
		}
	}
}
