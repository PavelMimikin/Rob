using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AK.Wwise;
using AK.Wwise.Unity.WwiseAddressables;

namespace Content.ContentWrappers
{
	public class SoundBankContent : ILoadedContent, ISoundBankContent
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SoundBankContent _003C_003E4__this;

			private WwiseAddressableSoundBank _003Cbank_003E5__2;

			private float _003CtimeoutTime_003E5__3;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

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
		private struct _003CUnload_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SoundBankContent _003C_003E4__this;

			private WwiseAddressableSoundBank _003Cbank_003E5__2;

			private float _003CtimeoutTime_003E5__3;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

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

		private const float _timeoutSeconds = 30f;

		private readonly Bank _bank;

		private BankLoadState _state;

		public bool IsLoaded
		{
			get
			{
				return false;
			}
		}

		public float PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		public string LoadedLanguage
		{
			get
			{
				return null;
			}
		}

		public SoundBankContent(Bank bank)
		{
		}

		[AsyncStateMachine(typeof(_003CLoad_003Ed__10))]
		public Task Load()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnload_003Ed__11))]
		public Task Unload()
		{
			return null;
		}
	}
}
