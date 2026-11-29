using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class PeopleService : IPeopleService, IReleasable
{
	private const string CHEATER_KEY = "cheater";

	private const string TESTER_KEY = "cheater";

	private static string[] RemovedKeys;

	private IStateManager stateManager;

	private IRepository<UserParametersInfoEntry> userParametersInfoRepository;

	private IRepository<UserParameterEntry> userParameterRepository;

	[CompilerGenerated]
	private Func<Task> m_OnUserCardChange;

	[CompilerGenerated]
	private Func<Task> m_OnClearedCard;

	[CompilerGenerated]
	private Func<Task> m_OnFilledCustomParams;

	public bool IsNeedToClear
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public event Func<Task> OnUserCardChange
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

	public event Func<Task> OnClearedCard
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

	public event Func<Task> OnFilledCustomParams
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

	public void SendPeopleCard()
	{
	}

	public void ClearCustomParams()
	{
	}

	private IEnumerable<UserParameterEntry> GetCustomParams()
	{
		return null;
	}

	public long GetCustomParamsCount()
	{
		return 0L;
	}

	public PeopleService(IStateManager stateManager, IRepository<UserParametersInfoEntry> userParametersInfoRepository, IRepository<UserParameterEntry> userParameterRepository)
	{
	}

	public string[] GetKeys()
	{
		return null;
	}

	public bool Contains(string key)
	{
		return false;
	}

	public void SetNull(string key)
	{
	}

	public void RemoveNulls()
	{
	}

	public bool Remove(string key)
	{
		return false;
	}

	public void Clear()
	{
	}

	public bool SetValue(string key, bool value)
	{
		return false;
	}

	public bool SetValue(string key, long value)
	{
		return false;
	}

	public bool SetValue(string key, double value)
	{
		return false;
	}

	public bool SetValue(string key, string value)
	{
		return false;
	}

	public bool TryGetBool(string key, out bool result)
	{
		result = default;
		return false;
	}

	public bool TryGetLong(string key, out long result)
	{
		result = default;
		return false;
	}

	public bool TryGetDouble(string key, out double result)
	{
		result = default;
		return false;
	}

	public bool TryGetString(string key, out string result)
	{
		result = null;
		return false;
	}

	public bool TryGetAny(string key, out object result)
	{
		result = null;
		return false;
	}

	public object GetAny(string key)
	{
		return null;
	}

	public bool ContainsUpdates()
	{
		return false;
	}

	public void ReleaseUpdated()
	{
	}

	public IReadOnlyDictionary<string, object> GetEntireParameters()
	{
		return null;
	}

	public IReadOnlyDictionary<string, object> GetUpdatedParameters()
	{
		return null;
	}

	private IReadOnlyDictionary<string, object> ToDictionary(IReadOnlyList<UserParameterEntry> parameters)
	{
		return null;
	}

	private UserParametersInfoEntry GetUserParametersInfo()
	{
		return null;
	}

	public void Release()
	{
	}
}
