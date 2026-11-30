using System;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Domain.Entities.Events;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IEventService : IReleasable
	{
		long Count { get; }

		event Action OnFullStack;

		void AddEvent(IEventEntity eventEntity);

		void AddEventOrReplace(IEventEntity eventEntity);

		void AddEventForUser(IEventEntity eventEntity, long userId);

		void Clear();
	}
}
