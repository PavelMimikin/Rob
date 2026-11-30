using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class SessionSearch : Handle
	{
		public SessionSearch()
		{
		}

		public SessionSearch(IntPtr innerHandle)
		{
		}

		public Result CopySearchResultByIndex(ref SessionSearchCopySearchResultByIndexOptions options, out SessionDetails outSessionHandle)
		{
			outSessionHandle = null;
			return Result.Success;
		}

		public void Find(ref SessionSearchFindOptions options, object clientData, SessionSearchOnFindCallback completionDelegate)
		{
		}

		public uint GetSearchResultCount(ref SessionSearchGetSearchResultCountOptions options)
		{
			return 0u;
		}

		public void Release()
		{
		}

		public Result RemoveParameter(ref SessionSearchRemoveParameterOptions options)
		{
			return Result.Success;
		}

		public Result SetMaxResults(ref SessionSearchSetMaxResultsOptions options)
		{
			return Result.Success;
		}

		public Result SetParameter(ref SessionSearchSetParameterOptions options)
		{
			return Result.Success;
		}

		public Result SetSessionId(ref SessionSearchSetSessionIdOptions options)
		{
			return Result.Success;
		}

		public Result SetTargetUserId(ref SessionSearchSetTargetUserIdOptions options)
		{
			return Result.Success;
		}
	}
}
