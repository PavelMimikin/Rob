using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Unit;
using UI;

namespace Game.Global.Chat;

public class ChatTabVisibilityUpdater : IUpdater
{
	private readonly List<(TabView<Unit>, ChatTab, IText)> _tabViews;

	public ChatTabVisibilityUpdater(List<(TabView<Unit>, ChatTab, IText)> tabViews)
	{
	}

	public void Update()
	{
	}
}
