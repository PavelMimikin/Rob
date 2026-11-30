using System;
using System.Runtime.Serialization;

namespace Tripolygon.UModeler.Models
{
	[Serializable]
	public class UMPropertyException : SystemException, ISerializable
	{
		private string propertyName;

		public override string Message
		{
			get
			{
				return null;
			}
		}

		public virtual string ParamName
		{
			get
			{
				return null;
			}
		}

		public UMPropertyException()
		{
		}

		public UMPropertyException(string message)
		{
		}

		public UMPropertyException(string message, Exception innerException)
		{
		}

		public UMPropertyException(string message, string propertyName, Exception innerException)
		{
		}

		public UMPropertyException(string message, string propertyName)
		{
		}

		protected UMPropertyException(SerializationInfo info, StreamingContext context)
		{
		}

		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
