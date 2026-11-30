using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Steam;
using Steamworks;
using UnityEngine;

namespace Game.Global.Steam.Friends
{
	public class SteamFriendsProvider : IUpdater, IDisposable
	{
		private readonly SteamModel _model;

		private readonly Dictionary<ulong, SteamFriend> _friends;

		private readonly Queue<SteamFriend> _pendingAvatars;

		private Callback<FriendRichPresenceUpdate_t> _friendRichPresenceUpdate;

		private Callback<PersonaStateChange_t> _personaStateChange;

		private bool _isInitialized;

		private bool _isDirty;

		public SteamFriendsProvider(SteamModel model)
		{
		}

		public void Dispose()
		{
		}

		public void Update()
		{
		}

		private void Reinitialize()
		{
		}

		private void UpdateAvatars()
		{
		}

		private static Texture2D CreateAvatar(int handle)
		{
			return null;
		}

		private void UpdateFriends()
		{
		}

		private void OnFriendRichPresenceUpdate(FriendRichPresenceUpdate_t pCallback)
		{
		}

		private void OnPersonaStateChange(PersonaStateChange_t pCallback)
		{
		}

		private SteamFriend CreateOrUpdateFriend(CSteamID friendId)
		{
			return null;
		}

		private bool IsFriendPlayingCurrentGame(CSteamID friendId)
		{
			return false;
		}

		private void ClearDirtyFlag()
		{
		}

		private static void UpdateFriendPresence(SteamFriend friend, CSteamID friendId)
		{
		}
	}
}
