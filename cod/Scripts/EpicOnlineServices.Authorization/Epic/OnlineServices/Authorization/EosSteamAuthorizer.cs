using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Utils;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Game.Steam;

namespace Epic.OnlineServices.Authorization
{
	public class EosSteamAuthorizer : IEosAuthorizer
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLogin_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<string, IdToken>> _003C_003Et__builder;

			public EosSteamAuthorizer _003C_003E4__this;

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

		private const string _ticketIdentity = "epiconlineservices";

		private readonly SteamWebApiTicketProvider _ticketProvider;

		[AsyncStateMachine(typeof(_003CLogin_003Ed__2))]
		public IAwaiter<IEither<string, IdToken>> Login(ConnectInterface connectInterface)
		{
			return null;
		}

		private IAwaiter<IEither<string, IdToken>> Authorize(ConnectInterface connectInterface, string ticket)
		{
			return null;
		}

		private void CreateUser(ConnectInterface connectInterface, ContinuanceToken continuanceToken, Awaiter<IEither<string, IdToken>> awaiter)
		{
		}

		private void CopyIdToken(ConnectInterface connectInterface, ProductUserId productUserId, Awaiter<IEither<string, IdToken>> awaiter)
		{
		}
	}
}
