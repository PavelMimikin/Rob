using System;

namespace Epic.OnlineServices.Lobby
{
	public sealed class LobbySearch : Handle
	{
		public LobbySearch()
		{
		}

		public LobbySearch(IntPtr innerHandle)
		{
		}

		public Result CopySearchResultByIndex(ref LobbySearchCopySearchResultByIndexOptions options, out LobbyDetails outLobbyDetailsHandle)
		{
			outLobbyDetailsHandle = null;
			return Result.Success;
		}

		public void Find(ref LobbySearchFindOptions options, object clientData, LobbySearchOnFindCallback completionDelegate)
		{
		}

		public uint GetSearchResultCount(ref LobbySearchGetSearchResultCountOptions options)
		{
			return 0u;
		}

		public void Release()
		{
		}

		public Result RemoveParameter(ref LobbySearchRemoveParameterOptions options)
		{
			return Result.Success;
		}

		public Result SetLobbyId(ref LobbySearchSetLobbyIdOptions options)
		{
			return Result.Success;
		}

		public Result SetMaxResults(ref LobbySearchSetMaxResultsOptions options)
		{
			return Result.Success;
		}

		public Result SetParameter(ref LobbySearchSetParameterOptions options)
		{
			return Result.Success;
		}

		public Result SetTargetUserId(ref LobbySearchSetTargetUserIdOptions options)
		{
			return Result.Success;
		}
	}
}
