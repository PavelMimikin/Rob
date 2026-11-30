using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Models.Models.ClanSummaryData;

namespace Models.Replication.ClanSummaryDataCollectionSerializer
{
	public interface IClanSummaryDataCollectionSerializer
	{
		void Write(IBinaryWriteStream stream, int count, IEnumerable<IClanSummaryData> items);

		void Read(IBinaryReadStream stream, out IReadOnlyList<IClanSummaryData> items);
	}
}
