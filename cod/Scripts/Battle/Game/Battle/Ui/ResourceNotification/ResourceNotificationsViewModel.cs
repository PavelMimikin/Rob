using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content.Disposable;

namespace Game.Battle.Ui.ResourceNotification
{
	public class ResourceNotificationsViewModel
	{
		public IDisposableContent<ResourceNotificationView> ViewToAdd;

		public readonly HashSet<IDisposableContent<ResourceNotificationView>> ViewsToRemove;

		[TupleElementNames(new string[] { "view", "timeToRemove" })]
		public readonly List<ValueTuple<IDisposableContent<ResourceNotificationView>, long>> ViewsToMove;
	}
}
