using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.UserColor;
using Game.UI;

namespace Game.Global.Chat
{
	public class PrivateChatContactsViewUpdater : IUpdater
	{
		private class Comparer : IComparer<PrivateChannel>
		{
			[CompilerGenerated]
			private static readonly Comparer _003CInstance_003Ek__BackingField;

			public static Comparer Instance
			{
				[CompilerGenerated]
				get
				{
					return _003CInstance_003Ek__BackingField;
				}
			}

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

		[TupleElementNames(new string[] { "privateChannel", "view", "lastTs" })]
		private readonly Dictionary<long, ValueTuple<PrivateChannel, IDisposableContent<PrivateChatContactView>, long>> _views;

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
}
