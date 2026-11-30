using System.Runtime.CompilerServices;
using DevToDev.Core.Internal.Backends;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Domain.Entities
{
	internal sealed class PackageEntity
	{
		[CompilerGenerated]
		private readonly string _003CLanguage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CApplicationVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CApplicationBuildVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CSdkVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CSdkCodeVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CBundle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CPlatformKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CEngine_003Ek__BackingField;

		[CompilerGenerated]
		private readonly JObject[] _003CEventJsons_003Ek__BackingField;

		public readonly string Uuid;

		public string Language
		{
			[CompilerGenerated]
			get
			{
				return _003CLanguage_003Ek__BackingField;
			}
		}

		public string ApplicationVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CApplicationVersion_003Ek__BackingField;
			}
		}

		public string ApplicationBuildVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CApplicationBuildVersion_003Ek__BackingField;
			}
		}

		public string SdkVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CSdkVersion_003Ek__BackingField;
			}
		}

		public long SdkCodeVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CSdkCodeVersion_003Ek__BackingField;
			}
		}

		public string Bundle
		{
			[CompilerGenerated]
			get
			{
				return _003CBundle_003Ek__BackingField;
			}
		}

		public string PlatformKey
		{
			[CompilerGenerated]
			get
			{
				return _003CPlatformKey_003Ek__BackingField;
			}
		}

		public string Engine
		{
			[CompilerGenerated]
			get
			{
				return _003CEngine_003Ek__BackingField;
			}
		}

		public JObject[] EventJsons
		{
			[CompilerGenerated]
			get
			{
				return _003CEventJsons_003Ek__BackingField;
			}
		}

		public PackageEntity(string language, string applicationVersion, string applicationBuildVersion, string sdkVersion, long sdkCodeVersion, string bundle, string platformKey, string engine, JObject[] eventJsons)
		{
		}

		public Package ToPackage()
		{
			return null;
		}

		public JObject ToJson()
		{
			return null;
		}
	}
}
