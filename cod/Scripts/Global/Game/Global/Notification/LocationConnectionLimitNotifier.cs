using System;
using Framework.Core.Now;
using Game.Global.Localization;
using Game.Global.Models;
using Game.Shared.Models;
using Models.Models.ExpiringResource;
using Models.References;
using UI;

namespace Game.Global.Notification
{
	public class LocationConnectionLimitNotifier
	{
		private readonly RegionUserModel _regionUserModel;

		private readonly INow _now;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly Text<TimeSpan> _limitText;

		public LocationConnectionLimitNotifier(GlobalModel globalModel, PopupNotificationKeys popupNotificationKeys)
		{
		}

		public bool TryNotify(BattleModeDescription battleMode)
		{
			return false;
		}

		private bool TryGetConnectionResource(BattleModeDescription battleMode, out ExpiringResourceModel connection)
		{
			connection = null;
			return false;
		}
	}
}
