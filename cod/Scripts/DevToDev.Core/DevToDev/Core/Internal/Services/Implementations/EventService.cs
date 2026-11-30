using System;
using System.Runtime.CompilerServices;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Controllers;
using DevToDev.Core.Internal.Domain.Entities.Events;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal class EventService : IEventService, IReleasable
	{
		private IStateManager stateManager;

		private IEventsController eventController;

		private IRepository<UserEntry> userRepository;

		private IRepository<EventEntry> eventRepository;

		public long Count
		{
			get
			{
				return 0L;
			}
		}

		public event Action OnFullStack
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public EventService(IStateManager stateManager, IEventsController eventController, IRepository<UserEntry> userRepository, IRepository<EventEntry> eventRepository)
		{
		}

		public void Release()
		{
		}

		public void AddEvent(IEventEntity eventEntity)
		{
		}

		public void AddEventOrReplace(IEventEntity eventEntity)
		{
		}

		public void AddEventForUser(IEventEntity eventEntity, long userId)
		{
		}

		private void AddEventForUser(IEventEntity eventEntity, UserEntry userEntry)
		{
		}

		public void Clear()
		{
		}

		private bool ValidateExcludeAll()
		{
			return false;
		}

		private void CheckForFullStack()
		{
		}
	}
}
