using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global;
using Game.Global.UI;
using Game.Shared.Models;
using UI;

namespace Game.Battle
{
	public class ConfiscationCountdownNotificationViewUpdater : IUpdater
	{
		private readonly GlobalNotificationModel _globalNotificationModel;

		private readonly ConfiscationFinalMessageView _messageView;

		private readonly CountdownNotificationView _countdownView;

		private readonly long _realmLifetimeEndTs;

		private readonly INow _now;

		private readonly int _finalCountdownSeconds;

		private readonly int _messageLeadSeconds;

		private bool _messageShown;

		public ConfiscationCountdownNotificationViewUpdater(GlobalModel globalModel, ConfiscationFinalMessageView messageView, CountdownNotificationView countdownView, IRegisterDisposable registerDisposable, INow now, int finalCountdownSeconds, int messageLeadSeconds)
		{
		}

		public void Update()
		{
		}

		private void HideMessage()
		{
		}
	}
}
