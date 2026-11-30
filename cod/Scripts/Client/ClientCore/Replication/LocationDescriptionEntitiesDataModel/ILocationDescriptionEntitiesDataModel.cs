using System.Collections.Generic;
using ClientCore.DataModel;

namespace ClientCore.Replication.LocationDescriptionEntitiesDataModel
{
	public interface ILocationDescriptionEntitiesDataModel
	{
		IReadOnlyDictionary<int, IDataModel> DataModels { get; }

		bool TryGet(int entityId, out IDataModel dataModel);
	}
}
