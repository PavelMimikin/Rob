using System;
using System.Runtime.Serialization;

namespace Tripolygon.UModeler.Models
{
	[Serializable]
	public class UMPropertyNullException : UMPropertyException
	{
		public UMPropertyNullException()
		{
		}

		public UMPropertyNullException(string propertyName)
		{
		}

		public UMPropertyNullException(string message, Exception innerException)
		{
		}

		public UMPropertyNullException(string propertyName, string message)
		{
		}

		protected UMPropertyNullException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
