using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.ClanLog;
using Models.References.Clan;

namespace Models.Models.ClanLogs
{
	public class ClanLogsModel
	{
		private readonly IPrimitiveData<ClanLogSlotDescription> _lastLogsSlot;

		private readonly Dictionary<ClanLogSlotDescription, ClanLogModel> _logModels;

		private readonly IPooledBinaryWriteStream _writeStream;

		private readonly ClanLogSerializer _clanLogSerializer;

		public ClanLogSlotDescription LastLogSlot
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<ClanLogSlotDescription, ClanLogModel> LogModels
		{
			get
			{
				return null;
			}
		}

		public ClanLogsModel(ReferenceMapData<ClanLogSlotDescription, ByteArrayData> logs, IPrimitiveData<ClanLogSlotDescription> lastLogsSlot)
		{
		}

		public void Add(ClanLogValue value)
		{
		}

		public void Unset()
		{
		}

		private void NextSlot()
		{
		}
	}
}
