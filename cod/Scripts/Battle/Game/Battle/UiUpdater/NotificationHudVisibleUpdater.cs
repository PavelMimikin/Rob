using Core.Updater;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.PopUpPresentationDialog;
using UnityEngine;

namespace Game.Battle.UiUpdater
{
	public class NotificationHudVisibleUpdater : IUpdater
	{
		private readonly RectTransform _notificationHudContainer;

		private readonly PopUpPresentationDialogModel _presentationDialogModel;

		private readonly TalkDialogModel _talkDialogModel;

		private bool _isVisible;

		public NotificationHudVisibleUpdater(RectTransform notificationHudContainer, PopUpPresentationDialogModel presentationDialogModel, TalkDialogModel talkDialogModel)
		{
		}

		public void Update()
		{
		}

		private bool IsVisible()
		{
			return false;
		}
	}
}
