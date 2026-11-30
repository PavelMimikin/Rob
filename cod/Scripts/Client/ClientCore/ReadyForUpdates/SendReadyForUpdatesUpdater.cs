using System;
using Framework.Ecs.Message;
using Models.Messages;

namespace ClientCore.ReadyForUpdates
{
	public class SendReadyForUpdatesUpdater
	{
		private readonly Action<IMessage> _send;

		private readonly ReadyForUpdatesModel _readyForUpdatesModel;

		private readonly ReadyForUpdatesMessage _message;

		public SendReadyForUpdatesUpdater(Action<IMessage> send, ReadyForUpdatesModel readyForUpdatesModel)
		{
		}

		public void Update()
		{
		}
	}
}
