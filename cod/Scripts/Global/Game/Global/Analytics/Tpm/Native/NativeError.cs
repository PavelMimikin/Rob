using System.Runtime.CompilerServices;

namespace Game.Global.Analytics.Tpm.Native
{
	public sealed class NativeError
	{
		[CompilerGenerated]
		private readonly string _003CDomain_003Ek__BackingField;

		[CompilerGenerated]
		private readonly uint? _003CCode_003Ek__BackingField;

		public string Domain
		{
			[CompilerGenerated]
			get
			{
				return _003CDomain_003Ek__BackingField;
			}
		}

		public uint? Code
		{
			[CompilerGenerated]
			get
			{
				return _003CCode_003Ek__BackingField;
			}
		}

		public NativeError(string domain, uint? code)
		{
		}

		public static NativeError Managed()
		{
			return null;
		}
	}
}
