using Core.Updater;
using Models.Models.PrimitiveModel;

namespace Game.Global.PlayerPrefsFile
{
	public class ResetPlayerPrefsUpdater : IUpdater
	{
		private readonly PrimitiveModel<long> _creationTs;

		private readonly PlayerPrefsModel _playerPrefsModel;

		public ResetPlayerPrefsUpdater(PrimitiveModel<long> creationTs, PlayerPrefsModel playerPrefsModel)
		{
		}

		public void Update()
		{
		}
	}
}
