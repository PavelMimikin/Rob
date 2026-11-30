using System.Runtime.CompilerServices;

namespace DevToDev.Analytics.UnityWrapper.Windows
{
	public sealed class DTDRemoteConfigChangeKey
	{
		[CompilerGenerated]
		private readonly string _003CKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DTDRemoteConfigSource _003CSource_003Ek__BackingField;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return _003CKey_003Ek__BackingField;
			}
		}

		public DTDRemoteConfigSource Source
		{
			[CompilerGenerated]
			get
			{
				return _003CSource_003Ek__BackingField;
			}
		}

		internal DTDRemoteConfigChangeKey(string key, DTDRemoteConfigSource source)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
