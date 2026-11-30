using System.Collections.Generic;
using Framework.Core.BinaryStream;

namespace Models.Replication.Cheats.CollidersListSerializer
{
	public interface ICollidersListSerializer
	{
		void Encode(IBinaryWriteStream stream, List<BoxColliderSerializerData> boxes);

		void Decode(IBinaryReadStream stream, List<BoxColliderSerializerData> boxes);
	}
}
