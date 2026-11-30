using System;
using Models.References;

namespace Game.Shared
{
	public class NetworkStatusModel
	{
		public bool IsStartGameResolved;

		public bool WaitMainMenuInput;

		public bool NeedGoToMainMenu;

		[Obsolete("Use only for cheats")]
		public bool CheatActivated;

		public bool NeedSendReadyMessage { get; set; }

		public INetworkCommand Command { get; private set; }

		public NetworkStep Step { get; set; }

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public RegionClusterDescription Region { get; private set; }

		public bool IsSendingMessage
		{
			get
			{
				return false;
			}
		}

		public NetworkSendMessage NetworkSendMessage { get; private set; }

		public void SendMessage(NetworkSendMessage networkSendMessage)
		{
		}

		public void MessageSended()
		{
		}

		public void SetCommand(INetworkCommand command)
		{
		}

		public void ClearCommand()
		{
		}

		public void NewRegion(RegionClusterDescription region)
		{
		}
	}
}
