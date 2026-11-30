using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Core.Updater;
using Game.Global.Localization;
using Game.Global.SkinCenter;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Models.References.Character.Customizer;
using Network.Connection;

namespace Game.Global.Reputation.Updaters
{
	public class ReputationChangeCharacterUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendMessage_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ReputationChangeCharacterUpdater _003C_003E4__this;

			public CharacterSexDescription characterSex;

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
		private struct _003CUpdateCustomizeCharacter_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ReputationChangeCharacterUpdater _003C_003E4__this;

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

		private readonly ReputationDialogModel _dialogModel;

		private readonly ReputationSceneModel _reputationSceneModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly IRoomConnection _roomConnection;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly BattleCharacterModel _playerServerModel;

		private CharacterSexDescription _characterSex;

		public ReputationChangeCharacterUpdater(ReputationDialogModel dialogModel, ReputationSceneModel reputationSceneModel, GlobalModel globalModel, SkinCenterModel skinCenterModel, IRoomConnection roomConnection, GlobalLocalizationKeys localizationKeys, BattleCharacterModel playerServerModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CUpdateCustomizeCharacter_003Ed__11))]
		private void UpdateCustomizeCharacter()
		{
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__12))]
		private Task SendMessage(CharacterSexDescription characterSex)
		{
			return null;
		}
	}
}
