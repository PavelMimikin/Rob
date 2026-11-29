using System.Collections.Generic;

namespace DevToDev.Analytics.UnityWrapper.Windows;

public sealed class DTDRemoteConfigUpdate
{
	public DTDRemoteConfigChangeKey[] Keys { get; }

	public bool UserCounting { get; }

	public string ActiveUserId { get; }

	public IDictionary<string, int> UsersData { get; }

	public string RemoteConfigData { get; }

	public string TestExperimentData { get; }

	public DTDRemoteConfigCollection RemoteConfig { get; }

	internal DTDRemoteConfigUpdate(DTDRemoteConfigChangeKey[] keys, bool userCounting, string activeUserId, IDictionary<string, int> usersData, string remoteConfigData, string testExperimentData, DTDRemoteConfigCollection remoteConfig)
	{
	}
}
