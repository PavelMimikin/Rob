using Core.Updater;
using Game.Global.Mail.Models;
using UnityEngine;

namespace Game.Battle.Mail
{
	public class MailUpdater : IUpdater
	{
		private readonly MailIndicationModel _indicationModel;

		private readonly GameObject _mailContainer;

		private bool? _isContainerActive;

		public MailUpdater(MailIndicationModel indicationModel, GameObject mailContainer)
		{
		}

		public void Update()
		{
		}
	}
}
