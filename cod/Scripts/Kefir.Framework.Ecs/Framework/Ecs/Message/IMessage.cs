using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Framework.Ecs.Message
{
	[global::System.Runtime.CompilerServices.NullableContext(1)]
	public interface IMessage : IData
	{
		string Type { get; }
	}
}
