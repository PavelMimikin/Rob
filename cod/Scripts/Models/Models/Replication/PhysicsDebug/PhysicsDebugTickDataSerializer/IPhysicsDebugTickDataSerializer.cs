using Framework.Core.BinaryStream;
using Models.Models.PhysicsDebug.Data;

namespace Models.Replication.PhysicsDebug.PhysicsDebugTickDataSerializer
{
	public interface IPhysicsDebugTickDataSerializer
	{
		void Encode(IBinaryWriteStream stream, PhysicsDebugTickData data);

		bool TryDecode(IBinaryReadStream stream, out PhysicsDebugTickData data);
	}
}
