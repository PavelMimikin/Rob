using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global;
using Game.Global.UserInited;
using Models.Models.UserRegion;
using Network.Connection;

namespace Game.MainMenu
{
	public class MainMenuTutorialUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSyncStep_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public MainMenuTutorialUpdater _003C_003E4__this;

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

		private const float _cooldown = 10f;

		private readonly UserRegionModel _userRegionModel;

		private readonly GlobalModel _globalModel;

		private readonly IRoomConnection _regionUserConnection;

		private readonly IInitedModel _regionUserInitedModel;

		private bool _isRequesting;

		private bool _isInited;

		private float _cooldownEndTs;

		public MainMenuTutorialUpdater(GlobalModel globalModel, IRoomConnection regionUserConnection, IInitedModel regionUserInitedModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSyncStep_003Ed__10))]
		private void SyncStep()
		{
		}
	}
}
