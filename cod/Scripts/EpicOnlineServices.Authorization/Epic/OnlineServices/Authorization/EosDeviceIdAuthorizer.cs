using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Utils;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Epic.OnlineServices.Authorization
{
	public class EosDeviceIdAuthorizer : IEosAuthorizer
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CAuthorize_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, IdToken>> _003C_003Et__builder;

			public ConnectInterface connectInterface;

			public EosDeviceIdAuthorizer _003C_003E4__this;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLogin_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, IdToken>> _003C_003Et__builder;

			public EosDeviceIdAuthorizer _003C_003E4__this;

			public ConnectInterface connectInterface;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoginAttempt_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, IdToken>> _003C_003Et__builder;

			public bool isLastAttempt;

			public EosDeviceIdAuthorizer _003C_003E4__this;

			public ConnectInterface connectInterface;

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

		private const int _maxAuthorizationRetries = 5;

		private readonly bool _useMultipleAuthorizationSetups;

		public EosDeviceIdAuthorizer(bool useMultipleAuthorizationSetups)
		{
		}

		[AsyncStateMachine(typeof(_003CLogin_003Ed__3))]
		public IAwaiter<IEither<string, IdToken>> Login(ConnectInterface connectInterface)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CLoginAttempt_003Ed__4))]
		private IAwaiter<IEither<string, IdToken>> LoginAttempt(ConnectInterface connectInterface, bool isLastAttempt)
		{
			return null;
		}

		private IAwaiter<IEither<string, Result>> DeleteDeviceId(ConnectInterface connectInterface)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CAuthorize_003Ed__6))]
		private IAwaiter<IEither<string, IdToken>> Authorize(ConnectInterface connectInterface)
		{
			return null;
		}

		private IAwaiter<IEither<string, IdToken>> LoginWithDeviceId(ConnectInterface connectInterface)
		{
			return null;
		}

		private static string GetDeviceName()
		{
			return null;
		}

		private static string GetPlayerDeviceName()
		{
			return null;
		}
	}
}
