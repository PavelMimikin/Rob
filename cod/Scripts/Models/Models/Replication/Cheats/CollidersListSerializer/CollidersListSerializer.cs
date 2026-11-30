using System.Collections.Generic;
using Framework.Core.BinaryStream;

namespace Models.Replication.Cheats.CollidersListSerializer
{
	public class CollidersListSerializer : ICollidersListSerializer
	{
		public void Encode(IBinaryWriteStream stream, List<BoxColliderSerializerData> boxes)
		{
		}

		private void EncodeBox(IBinaryWriteStream stream, BoxColliderSerializerData box)
		{
		}

		public void Decode(IBinaryReadStream stream, List<BoxColliderSerializerData> boxes)
		{
		}

		private void DecodeBox(IBinaryReadStream stream, BoxColliderSerializerData box)
		{
		}
	}
}
