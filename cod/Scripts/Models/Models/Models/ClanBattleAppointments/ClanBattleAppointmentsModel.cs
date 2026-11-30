using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.Data.Clan;
using Models.Models.ClanBattleAppointment;

namespace Models.Models.ClanBattleAppointments
{
	public class ClanBattleAppointmentsModel<T> : IEnumerable<ClanBattleAppointmentModel<T>>, IEnumerable where T : class, IEnumItem
	{
		private readonly Dictionary<T, ClanBattleAppointmentModel<T>> _models;

		public ClanBattleAppointmentModel<T> this[T description]
		{
			get
			{
				return null;
			}
		}

		public ClanBattleAppointmentsModel(ReadOnlyEnum<T> @enum, IReferenceMapData<T, ClanBattleAppointmentData> data)
		{
		}

		public IEnumerator<ClanBattleAppointmentModel<T>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
