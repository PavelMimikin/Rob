using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	public sealed class DTDRemoteConfigUpdate
	{
		[CompilerGenerated]
		private readonly DTDRemoteConfigChangeKey[] _003CKeys_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CUserCounting_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CActiveUserId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDictionary<string, int> _003CUsersData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CRemoteConfigData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CTestExperimentData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DTDRemoteConfigCollection _003CRemoteConfig_003Ek__BackingField;

		public DTDRemoteConfigChangeKey[] Keys
		{
			[CompilerGenerated]
			get
			{
				return _003CKeys_003Ek__BackingField;
			}
		}

		public bool UserCounting
		{
			[CompilerGenerated]
			get
			{
				return _003CUserCounting_003Ek__BackingField;
			}
		}

		public string ActiveUserId
		{
			[CompilerGenerated]
			get
			{
				return _003CActiveUserId_003Ek__BackingField;
			}
		}

		public IDictionary<string, int> UsersData
		{
			[CompilerGenerated]
			get
			{
				return _003CUsersData_003Ek__BackingField;
			}
		}

		public string RemoteConfigData
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoteConfigData_003Ek__BackingField;
			}
		}

		public string TestExperimentData
		{
			[CompilerGenerated]
			get
			{
				return _003CTestExperimentData_003Ek__BackingField;
			}
		}

		public DTDRemoteConfigCollection RemoteConfig
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoteConfig_003Ek__BackingField;
			}
		}

		internal DTDRemoteConfigUpdate(DTDRemoteConfigChangeKey[] keys, bool userCounting, string activeUserId, IDictionary<string, int> usersData, string remoteConfigData, string testExperimentData, DTDRemoteConfigCollection remoteConfig)
		{
		}
	}
}
