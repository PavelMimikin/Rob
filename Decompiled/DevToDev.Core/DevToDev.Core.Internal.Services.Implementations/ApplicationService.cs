using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Platforms;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class ApplicationService : IApplicationService, IReleasable
{
	private readonly IStateManager stateManager;

	private readonly IPlatform platform;

	private readonly IRepository<ProjectEntry> projectRepository;

	private readonly ITaskQueue mainTaskQueue;

	private bool initialized;

	[CompilerGenerated]
	private Func<Task> m_OnApplicationActivate;

	[CompilerGenerated]
	private Func<Task> m_OnApplicationDeactivate;

	public string ApplicationVersion
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event Func<Task> OnApplicationActivate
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

	public event Func<Task> OnApplicationDeactivate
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

	public ApplicationService(IStateManager stateManager, IPlatform platform, IRepository<ProjectEntry> projectRepository, ITaskQueue mainTaskQueue)
	{
	}

	public void Release()
	{
	}

	public void Initialize()
	{
	}

	public bool ValidateReadinessForInitialization()
	{
		return false;
	}

	private void EnsureInitialized()
	{
	}

	private void ApplicationActivateEventHandler()
	{
	}

	private void ApplicationDeactivateEventHandler()
	{
	}
}
