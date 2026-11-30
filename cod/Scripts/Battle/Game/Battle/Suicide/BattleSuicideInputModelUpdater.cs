using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inputs;
using Game.Global;
using Game.Global.Localization;
using Network.Connection;

namespace Game.Battle.Suicide
{
	public class BattleSuicideInputModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSuicideMessage_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public BattleSuicideInputModelUpdater _003C_003E4__this;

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

		private readonly InputModel _inputModel;

		private readonly IRoomConnection _roomConnection;

		private readonly InputActions _inputActions;

		private readonly INow _now;

		private readonly GlobalModel _globalModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SuicideLocalization _suicideLocalization;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private bool _isRequested;

		public BattleSuicideInputModelUpdater(InputModel inputModel, IRoomConnection roomConnection, InputActions inputActions, INow now, GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, SuicideLocalization suicideLocalization, GlobalLocalizationKeys globalLocalizationKeys)
		{
		}

		public void Update()
		{
		}

		private void OnSuicide()
		{
		}

		[AsyncStateMachine(typeof(_003CSendSuicideMessage_003Ed__12))]
		private void SendSuicideMessage()
		{
		}
	}
}
