using System;

namespace Epic.OnlineServices.Leaderboards
{
	public sealed class LeaderboardsInterface : Handle
	{
		public const int COPYLEADERBOARDDEFINITIONBYINDEX_API_LATEST = 1;

		public const int COPYLEADERBOARDDEFINITIONBYLEADERBOARDID_API_LATEST = 1;

		public const int COPYLEADERBOARDRECORDBYINDEX_API_LATEST = 2;

		public const int COPYLEADERBOARDRECORDBYUSERID_API_LATEST = 2;

		public const int COPYLEADERBOARDUSERSCOREBYINDEX_API_LATEST = 1;

		public const int COPYLEADERBOARDUSERSCOREBYUSERID_API_LATEST = 1;

		public const int DEFINITION_API_LATEST = 1;

		public const int GETLEADERBOARDDEFINITIONCOUNT_API_LATEST = 1;

		public const int GETLEADERBOARDRECORDCOUNT_API_LATEST = 1;

		public const int GETLEADERBOARDUSERSCORECOUNT_API_LATEST = 1;

		public const int LEADERBOARDRECORD_API_LATEST = 2;

		public const int LEADERBOARDUSERSCORE_API_LATEST = 1;

		public const int QUERYLEADERBOARDDEFINITIONS_API_LATEST = 2;

		public const int QUERYLEADERBOARDRANKS_API_LATEST = 2;

		public const int QUERYLEADERBOARDUSERSCORES_API_LATEST = 2;

		public const int TIME_UNDEFINED = -1;

		public const int USERSCORESQUERYSTATINFO_API_LATEST = 1;

		public LeaderboardsInterface()
		{
		}

		public LeaderboardsInterface(IntPtr innerHandle)
		{
		}

		public Result CopyLeaderboardDefinitionByIndex(ref CopyLeaderboardDefinitionByIndexOptions options, out Definition? outLeaderboardDefinition)
		{
			outLeaderboardDefinition = null;
			return Result.Success;
		}

		public Result CopyLeaderboardDefinitionByLeaderboardId(ref CopyLeaderboardDefinitionByLeaderboardIdOptions options, out Definition? outLeaderboardDefinition)
		{
			outLeaderboardDefinition = null;
			return Result.Success;
		}

		public Result CopyLeaderboardRecordByIndex(ref CopyLeaderboardRecordByIndexOptions options, out LeaderboardRecord? outLeaderboardRecord)
		{
			outLeaderboardRecord = null;
			return Result.Success;
		}

		public Result CopyLeaderboardRecordByUserId(ref CopyLeaderboardRecordByUserIdOptions options, out LeaderboardRecord? outLeaderboardRecord)
		{
			outLeaderboardRecord = null;
			return Result.Success;
		}

		public Result CopyLeaderboardUserScoreByIndex(ref CopyLeaderboardUserScoreByIndexOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
		{
			outLeaderboardUserScore = null;
			return Result.Success;
		}

		public Result CopyLeaderboardUserScoreByUserId(ref CopyLeaderboardUserScoreByUserIdOptions options, out LeaderboardUserScore? outLeaderboardUserScore)
		{
			outLeaderboardUserScore = null;
			return Result.Success;
		}

		public uint GetLeaderboardDefinitionCount(ref GetLeaderboardDefinitionCountOptions options)
		{
			return 0u;
		}

		public uint GetLeaderboardRecordCount(ref GetLeaderboardRecordCountOptions options)
		{
			return 0u;
		}

		public uint GetLeaderboardUserScoreCount(ref GetLeaderboardUserScoreCountOptions options)
		{
			return 0u;
		}

		public void QueryLeaderboardDefinitions(ref QueryLeaderboardDefinitionsOptions options, object clientData, OnQueryLeaderboardDefinitionsCompleteCallback completionDelegate)
		{
		}

		public void QueryLeaderboardRanks(ref QueryLeaderboardRanksOptions options, object clientData, OnQueryLeaderboardRanksCompleteCallback completionDelegate)
		{
		}

		public void QueryLeaderboardUserScores(ref QueryLeaderboardUserScoresOptions options, object clientData, OnQueryLeaderboardUserScoresCompleteCallback completionDelegate)
		{
		}
	}
}
