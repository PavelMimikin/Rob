using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.UserColor;
using Game.UI;

namespace Game.Global.Chat;

public class PrivateChatContactsViewUpdater : IUpdater
{
	private class Comparer : IComparer<PrivateChannel>
	{
		public static Comparer Instance { get; }

		public int Compare(PrivateChannel x, PrivateChannel y)
		{
			return 0;
		}

		private static long GetLastMessageTimestamp(PrivateChannel privateChannel)
		{
			return 0L;
		}
	}

	private readonly ChatDialogView _chatDialogView;

	private readonly UserColorViewDescriptions _userColorViewDescriptions;

	private readonly PrivateChatChannelsModel _privatesModel;

	private readonly List<PrivateChannel> _order;

	private readonly Dictionary<long, (PrivateChannel privateChannel, IDisposableContent<PrivateChatContactView> view, long lastTs)> _views;

	private readonly List<long> _toRemove;

	private readonly IComponentInstantiateContent<PrivateChatContactView> _contactTemplate;

	private readonly ClickableItemsModel<PrivateChannel> _clickableChannels;

	public PrivateChatContactsViewUpdater(ChatDialogView chatDialogView, UserColorViewDescriptions userColorViewDescriptions, PrivateChatChannelsModel privatesModel, IComponentInstantiateContent<PrivateChatContactView> contactTemplate, ClickableItemsModel<PrivateChannel> clickableChannels, IRegisterDisposable registerDisposable)
	{
	}

	public void Update()
	{
	}
}
