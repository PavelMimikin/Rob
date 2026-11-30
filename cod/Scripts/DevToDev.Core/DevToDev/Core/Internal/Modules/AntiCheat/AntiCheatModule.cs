using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Modules.AntiCheat;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.Backends;
using DevToDev.Core.Internal.Managers;

namespace DevToDev.Core.Internal.Modules.AntiCheat
{
	internal sealed class AntiCheatModule : IAntiCheatModule
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass4_0
		{
			public AntiCheatModule _003C_003E4__this;

			public string appKey;

			public string deviceId;

			internal bool _003CVerifyReceipt_003Eb__0()
			{
				return false;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CVerifyReceipt_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<VerifyResponse> _003C_003Et__builder;

			public AntiCheatModule _003C_003E4__this;

			public string receipt;

			private _003C_003Ec__DisplayClass4_0 _003C_003E8__1;

			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable<DevToDev.Core.Internal.Backends.Responses.Certificate.BaseCertificateResponse>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private ConfiguredTaskAwaitable<DevToDev.Core.Internal.Backends.Responses.ReceiptValidation.BaseReceiptValidationResponse>.ConfiguredTaskAwaiter _003C_003Eu__3;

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

		private readonly IStateManager stateManager;

		private readonly ITaskQueue mainTaskQueue;

		private readonly IBackend backend;

		public AntiCheatModule(IStateManager stateManager, ITaskQueue mainTaskQueue, IBackend backend)
		{
		}

		[AsyncStateMachine(typeof(_003CVerifyReceipt_003Ed__4))]
		public Task<VerifyResponse> VerifyReceipt(string receipt)
		{
			return null;
		}
	}
}
