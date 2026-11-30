using System;
using Core.Updater;
using Game.Battle.Inputs;
using Game.Common;
using Game.Global.SkinCenter;
using Game.Shared;
using Models.Models.Mail;

namespace Game.Global.Surrender
{
	public class SurrenderToFedsModelUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly InputActions _inputActions;

		private readonly NetworkStatusModel _networkStatusModel;

		private readonly MailboxModel _mailboxModel;

		private readonly Func<SkinCenterModel> _skinCenterModelProvider;

		public SurrenderToFedsModelUpdater(InputModel inputModel, GlobalModel globalModel, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent, InputActions inputActions, MailboxModel mailboxModel, Func<SkinCenterModel> skinCenterModelProvider)
		{
		}

		public void Update()
		{
		}

		private bool HasUnclaimedRealmMail()
		{
			return false;
		}
	}
}
