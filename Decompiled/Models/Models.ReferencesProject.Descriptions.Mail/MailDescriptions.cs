using Framework.Replication.Enum;
using Models.References.Mail;

namespace Models.ReferencesProject.Descriptions.Mail;

public static class MailDescriptions
{
	private static readonly Enum<MailDescription> _enum;

	public static ReadOnlyEnum<MailDescription> Enum => null;

	public static MailDescription TestCommon { get; }

	public static MailDescription TestRealm { get; }

	public static MailDescription TestPurchase { get; }

	public static MailDescription WelcomeMail { get; }

	public static MailDescription RewardMailNone { get; }

	public static MailDescription RewardMail { get; }

	public static MailDescription RewardMailNoneRealm { get; }

	public static MailDescription RewardMailRealm { get; }

	public static MailDescription ClanWarsMail { get; }

	private static MailDescription New(string id, bool isRealm, long expirationTime, bool isPurchase)
	{
		return null;
	}

	private static MailDescription CreateExpired(string id, long expirationTime, bool isPurchase)
	{
		return null;
	}

	private static MailDescription CreateRealm(string id, bool isPurchase)
	{
		return null;
	}
}
