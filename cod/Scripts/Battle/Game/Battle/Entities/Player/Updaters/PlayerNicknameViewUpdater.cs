using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.Models.PublicId;

namespace Game.Battle.Entities.Player.Updaters
{
	public class PlayerNicknameViewUpdater : IUpdater
	{
		private readonly KeyboardMemberPanelView _uiView;

		private readonly PublicIdModel _publicIdModel;

		private string _nickname;

		public PlayerNicknameViewUpdater(KeyboardMemberPanelView uiView, PublicIdModel publicIdModel)
		{
		}

		public void Update()
		{
		}
	}
}
