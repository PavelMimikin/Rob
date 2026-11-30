using Core.Updater;
using GameStates;
using Models.Models.PublicId;

namespace Game.Global.Logs
{
	public class PlayerLogUpdater : IUpdater
	{
		private const string _sentryIdKey = "game.uid";

		private readonly AuthorizationInfo _authorizationInfo;

		private readonly PublicIdModel _publicIdModel;

		private string _privateId;

		private string _nickname;

		public PlayerLogUpdater(AuthorizationInfo authorizationInfo, PublicIdModel publicIdModel)
		{
		}

		public void Update()
		{
		}
	}
}
