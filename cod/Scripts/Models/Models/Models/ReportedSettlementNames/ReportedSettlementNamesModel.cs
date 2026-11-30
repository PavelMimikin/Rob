using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Realm;

namespace Models.Models.ReportedSettlementNames
{
	public class ReportedSettlementNamesModel
	{
		private readonly DictionaryData<int, IPrimitiveData<long>> _data;

		public static int MaxKey
		{
			get
			{
				return 0;
			}
		}

		public ReportedSettlementNamesModel(DictionaryData<int, IPrimitiveData<long>> data)
		{
		}

		public bool CheckReport(SectorDescription sector, SettlementDescription settlement, long now)
		{
			return false;
		}

		public void Add(SectorDescription sector, SettlementDescription settlement, long now)
		{
		}

		private void RemoveOldestReport()
		{
		}

		private static int GetKey(SectorDescription sector, SettlementDescription settlement)
		{
			return 0;
		}

		public void Clear()
		{
		}
	}
}
