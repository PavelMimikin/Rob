using AK.Wwise;
using Core.Updater;

namespace Game.Battle
{
	public class InRoomStateSoundUpdater : IUpdater
	{
		private readonly AkRoomAwareObject _roomVisitor;

		private readonly State _insideRoomState;

		private readonly State _outsideRoomState;

		private bool _isInRoom;

		public InRoomStateSoundUpdater(AkRoomAwareObject roomVisitor, State insideRoomState, State outsideRoomState)
		{
		}

		public void Update()
		{
		}
	}
}
