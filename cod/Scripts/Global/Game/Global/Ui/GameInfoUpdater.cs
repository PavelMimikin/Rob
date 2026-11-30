using Core.Updater;
using Models.Models.PublicId;
using UI;

namespace Game.Global.UI
{
	public class GameInfoUpdater : IUpdater
	{
		private readonly PublicIdModel _publicIdModel;

		private readonly string _version;

		private readonly int _buildNumber;

		private readonly TextLabel<string, int, string> _idLabel;

		private long _publicId;

		public GameInfoUpdater(TextLabel<string, int, string> idLabel, PublicIdModel publicIdModel, string version, int buildNumber)
		{
		}

		public void Update()
		{
		}
	}
}
