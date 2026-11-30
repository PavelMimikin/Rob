using System.Collections.Generic;
using ClientCore.DataModel;
using Framework.Core.BinaryStream;
using Framework.Replication.Serializer.Binary.Read;
using Framework.Replication.Serializer.Binary.Write;
using Models.References;
using Models.References.Location;

namespace ClientCore.Replication.LocationDescriptionEntitiesDataModel
{
	public class LocationDescriptionEntitiesDataModel : ILocationDescriptionEntitiesDataModel
	{
		private readonly Dictionary<int, IDataModel> _entities;

		public IReadOnlyDictionary<int, IDataModel> DataModels
		{
			get
			{
				return null;
			}
		}

		public LocationDescriptionEntitiesDataModel(LocationDescription locationDescription, BattleModeDescription battleModeDescription, IReadBinarySerializer fromSerializer, IReadBinarySerializer updateSerializer, IWriteBinarySerializer writeSerializer, IPooledBinaryWriteStream writeStream)
		{
		}

		public bool TryGet(int entityId, out IDataModel dataModel)
		{
			dataModel = null;
			return false;
		}
	}
}
