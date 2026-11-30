using System.IO;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface IAttachmentContent
	{
		Stream GetStream();
	}
}
