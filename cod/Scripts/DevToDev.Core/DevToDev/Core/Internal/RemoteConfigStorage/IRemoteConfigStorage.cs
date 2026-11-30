using System;
using System.Collections.Generic;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.RemoteConfigStorage
{
	internal interface IRemoteConfigStorage : IReleasable
	{
		bool CurrentConfigIsUsed { get; set; }

		IDictionary<string, RemoteConfigValue> GetActiveConfig();

		void Initialize(string appId);

		void SetOnCompleteCallback(Action callback);

		bool IsAlreadyRead();

		void ResetIsReady();

		void RenameActiveConfig(string userId, bool isDefault);

		void RenameConfig(string fromUserId, string toUserId);

		void ReadConfig(string userId, bool cacheTestExperiment = false);

		void ClearLocalConfigs();

		void UpdateNewConfig(IDictionary<string, RemoteConfigValue> newConfig);

		void ActivateNewConfig();

		void WriteConfig(string userId, bool isDefault, IDictionary<string, RemoteConfigValue> config);

		void WriteConfig(string userId, bool isDefault, IDictionary<string, RemoteConfigValue> config, IDictionary<string, RemoteConfigValue> testConfig);

		void RemoveInactiveConfigs(string[] usersIds);

		void DeleteActiveConfig();

		void DeleteActiveConfigFiles();

		void DeleteTestExperimentFiles();

		void SetCountingType(bool isUserCounting);
	}
}
