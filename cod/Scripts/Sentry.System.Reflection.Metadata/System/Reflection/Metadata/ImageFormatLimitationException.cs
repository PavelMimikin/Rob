using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace System.Reflection.Metadata
{
	[Serializable]
	[NullableContext(2)]
	[Nullable(0)]
	internal class ImageFormatLimitationException : Exception
	{
		public ImageFormatLimitationException()
		{
		}

		public ImageFormatLimitationException(string message)
		{
		}

		public ImageFormatLimitationException(string message, Exception innerException)
		{
		}

		[NullableContext(1)]
		protected ImageFormatLimitationException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
