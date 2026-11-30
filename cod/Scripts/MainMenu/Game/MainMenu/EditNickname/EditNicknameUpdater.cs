using Core.Updater;
using Models.Models.UserRegion;

namespace Game.MainMenu.EditNickname
{
	public class EditNicknameUpdater : IUpdater
	{
		private readonly PlayerInfoModel _playerInfoModel;

		private readonly UserRegionModel _userRegionModel;

		private readonly EditNicknameView _view;

		public EditNicknameUpdater(UserRegionModel userRegionModel, PlayerInfoModel playerInfoModel, EditNicknameView view)
		{
		}

		public void Update()
		{
		}
	}
}
