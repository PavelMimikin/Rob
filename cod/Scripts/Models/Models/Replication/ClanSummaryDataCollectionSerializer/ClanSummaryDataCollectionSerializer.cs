using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Models.Models.ClanSummaryData;
using Models.Replication.ClanSummaryDataSerializer;

namespace Models.Replication.ClanSummaryDataCollectionSerializer
{
	public class ClanSummaryDataCollectionSerializer : IClanSummaryDataCollectionSerializer
	{
		private readonly int _maxCount;

		private readonly IClanSummaryDataSerializer _serializer;

		public ClanSummaryDataCollectionSerializer(int maxCount)
		{
		}

		public void Write(IBinaryWriteStream stream, int count, IEnumerable<IClanSummaryData> items)
		{
		}

		public void Read(IBinaryReadStream stream, out IReadOnlyList<IClanSummaryData> items)
		{
			items = null;
		}
	}
}
