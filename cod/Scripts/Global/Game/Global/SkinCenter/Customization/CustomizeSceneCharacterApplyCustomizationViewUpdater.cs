using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Core;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;

namespace Game.Global.SkinCenter.Customization
{
	public class CustomizeSceneCharacterApplyCustomizationViewUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCustomize_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public Task loadingTask;

			public CustomizeSceneCharacterApplyCustomizationViewUpdater _003C_003E4__this;

			public int version;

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

		private readonly ISkinLoadingModel _loadingModel;

		private readonly IApplyCustomization _applyCustomization;

		private readonly IRegisterDisposable _disposable;

		private int _loadingCounter;

		private int _lastAwaitedVersion;

		public CustomizeSceneCharacterApplyCustomizationViewUpdater(ISkinLoadingModel loadingModel, IApplyCustomization applyCustomization, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CCustomize_003Ed__7))]
		private void Customize(Task loadingTask, int version)
		{
		}
	}
}
