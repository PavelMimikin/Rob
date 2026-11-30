using System;
using System.Collections.Generic;
using System.IO;
using DevToDev.Core.External.Dependencies.Settings;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.External.Tools.Queue;

namespace DevToDev.Core.Internal.RemoteConfigStorage
{
	internal class RemoteConfigStorage : IRemoteConfigStorage, IReleasable
	{
		private readonly RemoteConfigConst remoteConfigConst;

		private readonly IStorageSettings storageSettings;

		private readonly ITaskQueue remoteConfigStorageQueue;

		private IDictionary<string, RemoteConfigValue> localAciveConfig;

		private IDictionary<string, RemoteConfigValue> localNewConfig;

		private string appId;

		private bool isRead;

		private string documentsDir;

		private Action onComplete;

		private string activeUserFolder;

		public bool CurrentConfigIsUsed { get; set; }

		public RemoteConfigStorage(IStorageSettings storageSettings, ITaskQueue remoteConfigStorageQueue)
		{
		}

		public void Release()
		{
		}

		public IDictionary<string, RemoteConfigValue> GetActiveConfig()
		{
			return null;
		}

		public void Initialize(string appId)
		{
		}

		public void SetOnCompleteCallback(Action callback)
		{
		}

		public bool IsAlreadyRead()
		{
			return false;
		}

		public void ResetIsReady()
		{
		}

		public void RenameActiveConfig(string userId, bool isDefault)
		{
		}

		public void RenameConfig(string fromUserId, string toUserId)
		{
		}

		public void ReadConfig(string userId, bool cacheTestExperiment = false)
		{
		}

		public void UpdateNewConfig(IDictionary<string, RemoteConfigValue> newConfig)
		{
		}

		public void ClearLocalConfigs()
		{
		}

		public void ActivateNewConfig()
		{
		}

		public void WriteConfig(string userId, bool isDefault, IDictionary<string, RemoteConfigValue> config)
		{
		}

		public void WriteConfig(string userId, bool isDefault, IDictionary<string, RemoteConfigValue> config, IDictionary<string, RemoteConfigValue> testConfig)
		{
		}

		public void RemoveInactiveConfigs(string[] usersIds)
		{
		}

		public void DeleteActiveConfig()
		{
		}

		public void DeleteActiveConfigFiles()
		{
		}

		public void DeleteTestExperimentFiles()
		{
		}

		private void DeleteTestExperimentFilesFor(string folder)
		{
		}

		public void SetCountingType(bool isUserCounting)
		{
		}

		private DirectoryInfo[] GetFolders()
		{
			return null;
		}

		private DirectoryInfo[] GetAllFolders()
		{
			return null;
		}

		private string GetStorageFolder()
		{
			return null;
		}

		private string GetActiveOnDeviceCounting(string docDir, DirectoryInfo[] allFolders, string currentUserId)
		{
			return null;
		}

		private string GetActiveOnUserCounting(string docDir, DirectoryInfo[] allFolders, string currentUserId)
		{
			return null;
		}

		private static IDictionary<string, RemoteConfigValue> ReadLocalConfig(string path)
		{
			return null;
		}

		private static void TryMove(string source, string destination)
		{
		}

		private static void TryDeleteFile(string path)
		{
		}

		private static void TryDeleteDirectory(string path)
		{
		}
	}
}
