using Core.Updater;
using Game.Global;

namespace Game.Start
{
	public class StopSoundBeforeQuittingUpdater : IUpdater
	{
		private readonly EndGameModel _endGameModel;

		private bool _isEndGame;

		public StopSoundBeforeQuittingUpdater(EndGameModel endGameModel)
		{
		}

		public void Update()
		{
		}
	}
}
