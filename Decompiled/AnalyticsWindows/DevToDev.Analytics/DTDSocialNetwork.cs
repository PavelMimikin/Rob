namespace DevToDev.Analytics;

public class DTDSocialNetwork
{
	public static DTDSocialNetwork Tumblr;

	public string Name { get; }

	public static DTDSocialNetwork Vkontakte { get; }

	public static DTDSocialNetwork Twitter { get; }

	public static DTDSocialNetwork Facebook { get; }

	public static DTDSocialNetwork GooglePlus { get; }

	public static DTDSocialNetwork WhatsApp { get; }

	public static DTDSocialNetwork Viber { get; }

	public static DTDSocialNetwork Evernote { get; }

	public static DTDSocialNetwork GoogleMail { get; }

	public static DTDSocialNetwork LinkedIn { get; }

	public static DTDSocialNetwork Pinterest { get; }

	public static DTDSocialNetwork Qzone { get; }

	public static DTDSocialNetwork Reddit { get; }

	public static DTDSocialNetwork Renren { get; }

	public DTDSocialNetwork(string name)
	{
	}

	public static DTDSocialNetwork Custom(string network)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
