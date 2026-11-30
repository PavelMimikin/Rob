using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Global.Notification;
using Game.Global.SoundEmit;
using Models.Models.KinematicObjectsController;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.Entities.KinematicObjectsController.Updaters
{
	public class KinematicObjectsControllerTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSwitch_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public KinematicObjectsControllerTargetActions _003C_003E4__this;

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

		private readonly IRoomConnection _battleRoomConnection;

		private readonly KinematicObjectsControllerModel _kinematicObjectsController;

		private readonly BattleScreenContent _content;

		private readonly GlobalModel _globalModel;

		private readonly KinematicObjectsControllerView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly SoundEmitter _soundEmitter;

		private bool _isRequesting;

		[CompilerGenerated]
		private readonly TargetAction _003CSwitchState_003Ek__BackingField;

		public TargetAction SwitchState
		{
			[CompilerGenerated]
			get
			{
				return _003CSwitchState_003Ek__BackingField;
			}
		}

		public KinematicObjectsControllerTargetActions(KinematicObjectsControllerModel kinematicObjectsController, IRoomConnection battleRoomConnection, BattleScreenContent content, GlobalModel globalModel, GlobalScreenContent globalContent, KinematicObjectsControllerView view, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		[AsyncStateMachine(typeof(_003CSwitch_003Ed__9))]
		private void Switch()
		{
		}

		private void Unavailable(LocalizedString localizedString, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}
	}
}
