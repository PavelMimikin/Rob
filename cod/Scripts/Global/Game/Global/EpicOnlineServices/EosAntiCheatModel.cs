using System.Collections.Generic;

namespace Game.Global.EpicOnlineServices
{
	public class EosAntiCheatModel
	{
		public readonly Queue<byte[]> ServerToClientMessages;

		public bool BeginSessionRequest;

		public bool SessionActive;
	}
}
