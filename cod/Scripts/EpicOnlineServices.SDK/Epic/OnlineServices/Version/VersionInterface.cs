namespace Epic.OnlineServices.Version
{
	public sealed class VersionInterface
	{
		public static readonly Utf8String COMPANY_NAME;

		public static readonly Utf8String COPYRIGHT_STRING;

		public const int HOTFIX = 1;

		public const int MAJOR = 1;

		public const int MINOR = 19;

		public const int PATCH = 2;

		public static readonly Utf8String PRODUCT_IDENTIFIER;

		public static readonly Utf8String PRODUCT_NAME;

		public static Utf8String GetVersion()
		{
			return null;
		}
	}
}
