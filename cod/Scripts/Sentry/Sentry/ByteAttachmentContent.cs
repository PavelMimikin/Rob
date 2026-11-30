using System.IO;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ByteAttachmentContent : IAttachmentContent
	{
		[CompilerGenerated]
		private readonly byte[] _003CBytes_003Ek__BackingField;

		internal byte[] Bytes
		{
			[CompilerGenerated]
			get
			{
				return _003CBytes_003Ek__BackingField;
			}
		}

		public ByteAttachmentContent(byte[] bytes)
		{
		}

		public Stream GetStream()
		{
			return null;
		}
	}
}
