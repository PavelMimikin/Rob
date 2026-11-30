using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data.Clan;
using Models.Models.ClanBattleBet;

namespace Models.Models.ClanBattleBets
{
	public class ClanBattleBetsModel<T> : IEnumerable<ClanBattleBetModel<T>>, IEnumerable where T : class, IEnumItem
	{
		private readonly Dictionary<T, ClanBattleBetModel<T>> _models;

		public ClanBattleBetModel<T> this[T description]
		{
			get
			{
				return null;
			}
		}

		public ClanBattleBetsModel(ReadOnlyEnum<T> @enum, IReferenceMapData<T, ClanBattleBetData> data)
		{
		}

		public IEnumerator<ClanBattleBetModel<T>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
