using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Content.ContentWrappers;
using Core;
using Core.Updater;

namespace Game.Global.Sounds
{
	public class LocalizedSoundBankUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CReload_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LocalizedSoundBankUpdater _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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

		private readonly GlobalModel _globalModel;

		private readonly SoundBankContent _localizedBank;

		private string _requestedLanguage;

		private bool _isReloading;

		private bool _isDisposed;

		public LocalizedSoundBankUpdater(GlobalModel globalModel, SoundBankContent localizedBank, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CReload_003Ed__7))]
		private void Reload()
		{
		}

		private void Dispose()
		{
		}
	}
}
