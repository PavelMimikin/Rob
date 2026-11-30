using System;
using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Bson
{
	[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
	public class BsonObjectId
	{
		[CompilerGenerated]
		private readonly byte[] _003CValue_003Ek__BackingField;

		public byte[] Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public BsonObjectId(byte[] value)
		{
		}
	}
}
