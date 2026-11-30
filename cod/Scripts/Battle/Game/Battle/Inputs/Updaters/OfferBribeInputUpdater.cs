using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Shared.Models;
using Models.Models.BattleCharacter;
using Network.Connection;

namespace Game.Battle.Inputs.Updaters
{
	public class OfferBribeInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendOfferBribeMessage_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public OfferBribeInputUpdater _003C_003E4__this;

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

		private readonly InputModel _offerBribeInput;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IRoomConnection _roomConnectionBattle;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly BribeLocalization _bribeLocalization;

		private bool _isSendingMessage;

		public OfferBribeInputUpdater(InputModel offerBribeInput, IBattleEntitiesModel battleEntitiesModel, IRoomConnection roomConnectionBattle, PersonalNotificationModel personalNotificationModel, BribeLocalization bribeLocalization)
		{
		}

		public void Update()
		{
		}

		private void TryOfferBribe(BattleCharacterModel model)
		{
		}

		[AsyncStateMachine(typeof(_003CSendOfferBribeMessage_003Ed__9))]
		private void SendOfferBribeMessage()
		{
		}
	}
}
