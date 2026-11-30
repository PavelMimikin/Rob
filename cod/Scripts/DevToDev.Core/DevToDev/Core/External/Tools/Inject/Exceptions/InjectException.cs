using System;
using System.Runtime.Serialization;

namespace DevToDev.Core.External.Tools.Inject.Exceptions
{
	[Serializable]
	internal class InjectException : Exception
	{
		public InjectException()
		{
		}

		public InjectException(string message)
		{
		}

		public InjectException(string message, Exception innerException)
		{
		}

		protected InjectException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
