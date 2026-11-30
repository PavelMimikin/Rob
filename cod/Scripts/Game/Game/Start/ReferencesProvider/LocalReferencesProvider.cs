using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Models.Models;

namespace Game.Start.ReferencesProvider
{
	public class LocalReferencesProvider : IReferencesProvider
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProvide_003Ed__2 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, References>> _003C_003Et__builder;

			public LocalReferencesProvider _003C_003E4__this;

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

		private readonly string _environment;

		public LocalReferencesProvider(string environment)
		{
		}

		[AsyncStateMachine(typeof(_003CProvide_003Ed__2))]
		public IAwaiter<IEither<StartGameError, References>> Provide(List<string> referencesUrls, string referencesHash)
		{
			return null;
		}
	}
}
