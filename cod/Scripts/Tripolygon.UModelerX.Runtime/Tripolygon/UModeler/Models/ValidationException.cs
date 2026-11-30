using System;

namespace Tripolygon.UModeler.Models
{
	public class ValidationException : SystemException
	{
		public ValidationException(string message)
		{
		}

		public ValidationException(string message, Exception innerException)
		{
		}
	}
}
