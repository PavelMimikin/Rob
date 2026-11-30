using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;

namespace Models.Models.ReportedPlayers
{
	public class ReportedPlayersModel
	{
		private class ReportedPlayer
		{
			[CompilerGenerated]
			private readonly long _003CPublicId_003Ek__BackingField;

			public long PublicId
			{
				[CompilerGenerated]
				get
				{
					return _003CPublicId_003Ek__BackingField;
				}
			}

			public long ReportCooldownEndTs { get; set; }

			public ReportedPlayer(long publicId, long reportCooldownEndTs)
			{
			}
		}

		private class ReportedPlayerComparer : Comparer<ReportedPlayer>
		{
			public override int Compare(ReportedPlayer first, ReportedPlayer second)
			{
				return 0;
			}
		}

		private readonly DictionaryData<long, IPrimitiveData<long>> _data;

		private readonly SortedSet<ReportedPlayer> _reportedPlayers;

		private readonly Dictionary<long, ReportedPlayer> _reportedPlayersByPublicId;

		public ReportedPlayersModel(DictionaryData<long, IPrimitiveData<long>> data)
		{
		}

		public bool CheckReport(long publicId, long now)
		{
			return false;
		}

		public void Add(long publicId, long now)
		{
		}

		private void UpdateReportedPlayer(ReportedPlayer reportedPlayer, long reportCooldownEndTs)
		{
		}

		private void RemoveOldestReport()
		{
		}

		private void AddReportedPlayer(long publicId, long reportCooldownEndTs)
		{
		}

		public void Clear()
		{
		}
	}
}
