using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Backends
{
	[IsReadOnly]
	internal struct HostSwitchResult
	{
		[CompilerGenerated]
		private readonly HostSwitchResultKind _003CKind_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CFailedHost_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CCurrentHost_003Ek__BackingField;

		public HostSwitchResultKind Kind
		{
			[CompilerGenerated]
			get
			{
				return _003CKind_003Ek__BackingField;
			}
		}

		public string FailedHost
		{
			[CompilerGenerated]
			get
			{
				return _003CFailedHost_003Ek__BackingField;
			}
		}

		public string CurrentHost
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentHost_003Ek__BackingField;
			}
		}

		private HostSwitchResult(HostSwitchResultKind kind, string failedHost, string currentHost)
		{
			_003CKind_003Ek__BackingField = HostSwitchResultKind.Switched;
			_003CFailedHost_003Ek__BackingField = null;
			_003CCurrentHost_003Ek__BackingField = null;
		}

		public static HostSwitchResult Switched(string failedHost, string nextHost)
		{
			return default(HostSwitchResult);
		}

		public static HostSwitchResult AlreadySwitched(string currentHost)
		{
			return default(HostSwitchResult);
		}

		public static HostSwitchResult Exhausted()
		{
			return default(HostSwitchResult);
		}
	}
}
