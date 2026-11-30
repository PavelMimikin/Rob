using System;
using Core.Updater;
using Game.Global;
using Game.Global.ModalDialog;
using Game.Global.Party;
using Models.Prediction.BattleInput;

namespace Game.Battle.Inputs
{
	public class InterruptBecomeRobberUpdater : IUpdater
	{
		private readonly BattleModel _battleModel;

		private readonly GlobalModel _globalModel;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly Action _reset;

		private readonly PartyModel _partyModel;

		private readonly BattleInputModel _battleInputModel;

		public InterruptBecomeRobberUpdater(BattleModel battleModel, GlobalModel globalModel, ModalDialogModel modalDialogModel, Action reset, PartyModel partyModel)
		{
		}

		public void Update()
		{
		}
	}
}
