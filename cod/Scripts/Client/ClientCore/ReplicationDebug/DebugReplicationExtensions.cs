using System;
using ClientCore.DataModel;
using Framework.Core.BinaryStream;

namespace ClientCore.ReplicationDebug
{
	public static class DebugReplicationExtensions
	{
		private const string _readTypeWhole = "whole";

		private const string _readTypeDiff = "diff";

		public static void From(this IDataModel dataModel, IBinaryReadStream stream, long tickIndex, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		private static void DebugFrom(IDataModel dataModel, IBinaryReadStream stream, long tickIndex, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		public static void Update(this IDataModel dataModel, IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		private static void DebugUpdate(IDataModel dataModel, IBinaryReadStream stream, bool hasUpdate, long fromTickIndex, long toTickIndex, bool forceRevert, DebugBattleReplicationModel debugBattleReplicationModel)
		{
		}

		private static void DebugRead(string readType, Action readAction, IDataModel dataModel, IBinaryReadStream stream, ReplicationSequencesModel replicationSequencesModel)
		{
		}
	}
}
