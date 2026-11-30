using System;

namespace UMX3rdParty.UnityMeshSimplifier
{
	public sealed class ValidateSimplificationOptionsException : Exception
	{
		private readonly string propertyName;

		public string PropertyName
		{
			get
			{
				return null;
			}
		}

		public override string Message
		{
			get
			{
				return null;
			}
		}

		public ValidateSimplificationOptionsException(string propertyName, string message)
		{
		}

		public ValidateSimplificationOptionsException(string propertyName, string message, Exception innerException)
		{
		}
	}
}
