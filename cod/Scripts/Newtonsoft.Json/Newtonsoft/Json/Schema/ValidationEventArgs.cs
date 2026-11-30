using System;

namespace Newtonsoft.Json.Schema
{
	[Obsolete("JSON Schema validation has been moved to its own package. See https://www.newtonsoft.com/jsonschema for more details.")]
	public class ValidationEventArgs : EventArgs
	{
		private readonly JsonSchemaException _ex;

		public JsonSchemaException Exception
		{
			get
			{
				return null;
			}
		}

		public string Path
		{
			get
			{
				return null;
			}
		}

		public string Message
		{
			get
			{
				return null;
			}
		}

		internal ValidationEventArgs(JsonSchemaException ex)
		{
		}
	}
}
