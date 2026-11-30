using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Framework.Ecs.Message
{
	public abstract class Message : CompositeData, IMessage, IData
	{
		public const int MaxTypeLength = 64;

		[global::System.Runtime.CompilerServices.Nullable(1)]
		public abstract string Type
		{
			[global::System.Runtime.CompilerServices.NullableContext(1)]
			get;
		}
	}
}
