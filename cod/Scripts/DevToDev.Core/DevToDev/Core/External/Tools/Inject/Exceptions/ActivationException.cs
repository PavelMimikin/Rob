using System;
using System.Runtime.Serialization;

namespace DevToDev.Core.External.Tools.Inject.Exceptions
{
	[Serializable]
	internal class ActivationException : Exception
	{
		public ActivationException()
		{
		}

		public ActivationException(string message)
		{
		}

		public ActivationException(string message, Exception innerException)
		{
		}

		protected ActivationException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
