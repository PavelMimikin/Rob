namespace Models.References.Realm
{
	public static class RealmId
	{
		public const int Offset = 1000;

		public const int Empty = 999;

		public const int MinValue = 999;

		public const int MaxValue = int.MaxValue;

		public static bool IsEmpty(int realmId)
		{
			return false;
		}

		public static bool Validate(int realmId)
		{
			return false;
		}
	}
}
