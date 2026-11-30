using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth
{
	public struct Credentials
	{
		public Utf8String Id
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Token
		{
			[IsReadOnly]
			get;
			set; }

		public LoginCredentialType Type
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr SystemAuthCredentialsOptions
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalCredentialType ExternalType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
