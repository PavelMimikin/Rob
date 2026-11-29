using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.Backends;
using DevToDev.Core.Internal.Controllers;
using DevToDev.Core.Internal.Domain.Entities;
using DevToDev.Core.Internal.Domain.Entities.Events;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Platforms;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Services.Implementations;

internal class ReportService : IReportService, IReleasable
{
	private IStateManager stateManager;

	private IEventsController eventsController;

	private IRepository<UserEntry> userRepository;

	private IRepository<EventEntry> eventRepository;

	private IRepository<PackageEntry> packageRepository;

	private IBackend backend;

	private IPlatform platform;

	private ITaskQueue mainTaskQueue;

	private ITaskQueue networkTaskQueue;

	private readonly HashSet<long> sendingPackageIds;

	private bool released;

	[CompilerGenerated]
	private Func<bool, Task> m_OnReportSend;

	public event Func<bool, Task> OnReportSend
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

	public ReportService(IStateManager stateManager, IEventsController eventsController, IRepository<UserEntry> userRepository, IRepository<EventEntry> eventRepository, IRepository<PackageEntry> packageRepository, IBackend backend, IPlatform platform, ITaskQueue mainTaskQueue, ITaskQueue networkTaskQueue)
	{
	}

	public void Release()
	{
	}

	public void SendFlashEvent(IEventEntity eventEntity)
	{
	}

	public void SendBufferedEvents()
	{
	}

	public void RemoveAllReports()
	{
	}

	private void SendBufferedReports()
	{
	}

	private void SendPackage(UserEntry user, PackageEntry package)
	{
	}

	private PackageEntity CreatePackage(params JObject[] eventJsons)
	{
		return null;
	}
}
