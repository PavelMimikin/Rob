using System.Runtime.CompilerServices;
using Framework.ENetCS.Managed;

namespace Framework.Network.Compression
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class Compression
	{
		[CompilerGenerated]
		private static readonly Compression _003CNone_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly Compression _003CRangeCoder_003Ek__BackingField;

		public static Compression None
		{
			[CompilerGenerated]
			get
			{
				return _003CNone_003Ek__BackingField;
			}
		}

		public static Compression RangeCoder
		{
			[CompilerGenerated]
			get
			{
				return _003CRangeCoder_003Ek__BackingField;
			}
		}

		public abstract void ApplyTo(Host host);

		public static Compression Custom(ICodec codec)
		{
			return null;
		}
	}
}
