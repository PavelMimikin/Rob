using Game.Global.PlayerPrefsFile;

namespace Game.Global
{
	public class ConfiscationModel
	{
		private readonly PlayerPrefsModel _playerPrefsModel;

		public bool CanShowPopup
		{
			get
			{
				return false;
			}
		}

		public long GetLastShowPopupTime
		{
			get
			{
				return 0L;
			}
		}

		public long GetLastShowNotificationTime
		{
			get
			{
				return 0L;
			}
		}

		public int LastRealmId
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public ConfiscationModel(PlayerPrefsModel playerPrefsModel)
		{
		}

		public void SetSkipConfiscationPopup(bool skip)
		{
		}

		public void SetLastShowPopupTime(long time)
		{
		}

		public void SetLastShowNotificationTime(long time)
		{
		}
	}
}
