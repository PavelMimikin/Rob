using System;

namespace Epic.OnlineServices.Achievements
{
	public sealed class AchievementsInterface : Handle
	{
		public const int ACHIEVEMENT_UNLOCKTIME_UNDEFINED = -1;

		public const int ADDNOTIFYACHIEVEMENTSUNLOCKEDV2_API_LATEST = 2;

		public const int ADDNOTIFYACHIEVEMENTSUNLOCKED_API_LATEST = 1;

		public const int COPYACHIEVEMENTDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2;

		public const int COPYACHIEVEMENTDEFINITIONV2BYINDEX_API_LATEST = 2;

		public const int COPYDEFINITIONBYACHIEVEMENTID_API_LATEST = 1;

		public const int COPYDEFINITIONBYINDEX_API_LATEST = 1;

		public const int COPYDEFINITIONV2BYACHIEVEMENTID_API_LATEST = 2;

		public const int COPYDEFINITIONV2BYINDEX_API_LATEST = 2;

		public const int COPYPLAYERACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 2;

		public const int COPYPLAYERACHIEVEMENTBYINDEX_API_LATEST = 2;

		public const int COPYUNLOCKEDACHIEVEMENTBYACHIEVEMENTID_API_LATEST = 1;

		public const int COPYUNLOCKEDACHIEVEMENTBYINDEX_API_LATEST = 1;

		public const int DEFINITIONV2_API_LATEST = 2;

		public const int DEFINITION_API_LATEST = 1;

		public const int GETACHIEVEMENTDEFINITIONCOUNT_API_LATEST = 1;

		public const int GETPLAYERACHIEVEMENTCOUNT_API_LATEST = 1;

		public const int GETUNLOCKEDACHIEVEMENTCOUNT_API_LATEST = 1;

		public const int PLAYERACHIEVEMENT_API_LATEST = 2;

		public const int PLAYERSTATINFO_API_LATEST = 1;

		public const int QUERYDEFINITIONS_API_LATEST = 3;

		public const int QUERYPLAYERACHIEVEMENTS_API_LATEST = 2;

		public const int STATTHRESHOLDS_API_LATEST = 1;

		public const int STATTHRESHOLD_API_LATEST = 1;

		public const int UNLOCKACHIEVEMENTS_API_LATEST = 1;

		public const int UNLOCKEDACHIEVEMENT_API_LATEST = 1;

		public AchievementsInterface()
		{
		}

		public AchievementsInterface(IntPtr innerHandle)
		{
		}

		public ulong AddNotifyAchievementsUnlocked(ref AddNotifyAchievementsUnlockedOptions options, object clientData, OnAchievementsUnlockedCallback notificationFn)
		{
			return 0uL;
		}

		public ulong AddNotifyAchievementsUnlockedV2(ref AddNotifyAchievementsUnlockedV2Options options, object clientData, OnAchievementsUnlockedCallbackV2 notificationFn)
		{
			return 0uL;
		}

		public Result CopyAchievementDefinitionByAchievementId(ref CopyAchievementDefinitionByAchievementIdOptions options, out Definition? outDefinition)
		{
			outDefinition = null;
			return Result.Success;
		}

		public Result CopyAchievementDefinitionByIndex(ref CopyAchievementDefinitionByIndexOptions options, out Definition? outDefinition)
		{
			outDefinition = null;
			return Result.Success;
		}

		public Result CopyAchievementDefinitionV2ByAchievementId(ref CopyAchievementDefinitionV2ByAchievementIdOptions options, out DefinitionV2? outDefinition)
		{
			outDefinition = null;
			return Result.Success;
		}

		public Result CopyAchievementDefinitionV2ByIndex(ref CopyAchievementDefinitionV2ByIndexOptions options, out DefinitionV2? outDefinition)
		{
			outDefinition = null;
			return Result.Success;
		}

		public Result CopyPlayerAchievementByAchievementId(ref CopyPlayerAchievementByAchievementIdOptions options, out PlayerAchievement? outAchievement)
		{
			outAchievement = null;
			return Result.Success;
		}

		public Result CopyPlayerAchievementByIndex(ref CopyPlayerAchievementByIndexOptions options, out PlayerAchievement? outAchievement)
		{
			outAchievement = null;
			return Result.Success;
		}

		public Result CopyUnlockedAchievementByAchievementId(ref CopyUnlockedAchievementByAchievementIdOptions options, out UnlockedAchievement? outAchievement)
		{
			outAchievement = null;
			return Result.Success;
		}

		public Result CopyUnlockedAchievementByIndex(ref CopyUnlockedAchievementByIndexOptions options, out UnlockedAchievement? outAchievement)
		{
			outAchievement = null;
			return Result.Success;
		}

		public uint GetAchievementDefinitionCount(ref GetAchievementDefinitionCountOptions options)
		{
			return 0u;
		}

		public uint GetPlayerAchievementCount(ref GetPlayerAchievementCountOptions options)
		{
			return 0u;
		}

		public uint GetUnlockedAchievementCount(ref GetUnlockedAchievementCountOptions options)
		{
			return 0u;
		}

		public void QueryDefinitions(ref QueryDefinitionsOptions options, object clientData, OnQueryDefinitionsCompleteCallback completionDelegate)
		{
		}

		public void QueryPlayerAchievements(ref QueryPlayerAchievementsOptions options, object clientData, OnQueryPlayerAchievementsCompleteCallback completionDelegate)
		{
		}

		public void RemoveNotifyAchievementsUnlocked(ulong inId)
		{
		}

		public void UnlockAchievements(ref UnlockAchievementsOptions options, object clientData, OnUnlockAchievementsCompleteCallback completionDelegate)
		{
		}
	}
}
