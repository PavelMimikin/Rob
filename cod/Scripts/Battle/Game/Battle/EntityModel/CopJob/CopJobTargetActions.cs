using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Battle.Entities.Building;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using Game.Common;
using Game.Global;
using Game.Global.Codex.Models;
using Game.Global.Localization;
using Game.Global.Notification;
using Game.Global.PlayerPrefsFile;
using Network.Connection;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.CopJob
{
	public class CopJobTargetActions
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CFinishCopJob_003Ed__38 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CopJobTargetActions _003C_003E4__this;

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
		private struct _003CStartCopJob_003Ed__35 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public CopJobTargetActions _003C_003E4__this;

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

		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly int _copPointEntityId;

		private readonly ClientCodexModel _clientCodexModel;

		private readonly LocalizationKeys _localizationKeys;

		private readonly IRoomConnection _roomConnectionsBattle;

		private readonly CopJobView _view;

		private readonly InputActions _inputActions;

		private readonly CopPresetViewDescriptions _copPresetViewDescriptions;

		private readonly TalkViewDescriptions _talkViewDescriptions;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly PlayerPrefsModel _playerPrefsModel;

		private bool _isInProcess;

		[CompilerGenerated]
		private readonly TargetAction _003CBecomeCopAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CBecomeCitizenAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CManageEquipAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CGetPaidAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CPoliceBadgeRepositoryAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CTalkAction_003Ek__BackingField;

		public TargetAction BecomeCopAction
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeCopAction_003Ek__BackingField;
			}
		}

		public TargetAction BecomeCitizenAction
		{
			[CompilerGenerated]
			get
			{
				return _003CBecomeCitizenAction_003Ek__BackingField;
			}
		}

		public TargetAction ManageEquipAction
		{
			[CompilerGenerated]
			get
			{
				return _003CManageEquipAction_003Ek__BackingField;
			}
		}

		public TargetAction GetPaidAction
		{
			[CompilerGenerated]
			get
			{
				return _003CGetPaidAction_003Ek__BackingField;
			}
		}

		public TargetAction PoliceBadgeRepositoryAction
		{
			[CompilerGenerated]
			get
			{
				return _003CPoliceBadgeRepositoryAction_003Ek__BackingField;
			}
		}

		public TargetAction TalkAction
		{
			[CompilerGenerated]
			get
			{
				return _003CTalkAction_003Ek__BackingField;
			}
		}

		public CopJobTargetActions(GlobalModel globalModel, BattleModel battleModel, IRoomConnection roomConnections, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, CopJobView view)
		{
		}

		private void GetPaidDialog()
		{
		}

		private void OpenPoliceBadgeRepository()
		{
		}

		[AsyncStateMachine(typeof(_003CStartCopJob_003Ed__35))]
		private void StartCopJob()
		{
		}

		private void Talk()
		{
		}

		private void FinishCopJobConfirmation()
		{
		}

		[AsyncStateMachine(typeof(_003CFinishCopJob_003Ed__38))]
		private void FinishCopJob()
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id)
		{
		}

		private void ShowChooseCopEquipDialog()
		{
		}

		private void OpenCopEquipDialog()
		{
		}
	}
}
