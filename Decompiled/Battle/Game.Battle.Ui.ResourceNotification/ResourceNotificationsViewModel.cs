using System.Collections.Generic;
using Content.Disposable;

namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationsViewModel
{
	public IDisposableContent<ResourceNotificationView> ViewToAdd;

	public readonly HashSet<IDisposableContent<ResourceNotificationView>> ViewsToRemove;

	public readonly List<(IDisposableContent<ResourceNotificationView> view, long timeToRemove)> ViewsToMove;
}
