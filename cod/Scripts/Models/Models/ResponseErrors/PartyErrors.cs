namespace Models.ResponseErrors
{
	public static class PartyErrors
	{
		public const string UserNotFound = "user_not_found";

		public const string Offline = "offline";

		public const string InParty = "in_party";

		public const string AlreadyInvited = "already_invited";

		public const string PartyNotFound = "party_not_found";

		public const string InviteTimeout = "invite_timeout";

		public const string NoFreeMemberSlot = "no_free_member_slot";

		public const string UserInRobbery = "user_in_robbery";

		public const string UserInClanBattle = "user_in_clan_battle";

		public const string UserIsObserving = "user_is_observing";
	}
}
