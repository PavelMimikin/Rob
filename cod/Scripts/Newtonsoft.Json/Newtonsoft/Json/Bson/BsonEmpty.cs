using System.Runtime.CompilerServices;

namespace Newtonsoft.Json.Bson
{
	internal class BsonEmpty : BsonToken
	{
		public static readonly BsonToken Null;

		public static readonly BsonToken Undefined;

		[CompilerGenerated]
		private readonly BsonType _003CType_003Ek__BackingField;

		public override BsonType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		private BsonEmpty(BsonType type)
		{
		}
	}
}
