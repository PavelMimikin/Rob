using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class RealmParams
{
	public int UsersLimit { get; }

	public long Lifetime { get; }

	public int RecommendedUsersCount { get; }

	public long RecommendedLifetime { get; }

	public RealmParams(int usersLimit, long lifetime, int recommendedUsersCount, long recommendedLifetime)
	{
	}

	public static RealmParams New(int usersLimit, long lifetime, int recommendedUsersCount, long recommendedLifetime)
	{
		return null;
	}
}
