using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct Token
	{
		public Utf8String App
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ClientId
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId AccountId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AccessToken
		{
			[IsReadOnly]
			get;
			set; }

		public double ExpiresIn
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ExpiresAt
		{
			[IsReadOnly]
			get;
			set; }

		public AuthTokenType AuthType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String RefreshToken
		{
			[IsReadOnly]
			get;
			set; }

		public double RefreshExpiresIn
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String RefreshExpiresAt
		{
			[IsReadOnly]
			get;
			set; }
	}
}
