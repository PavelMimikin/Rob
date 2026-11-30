using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct ExternalAccountInfo
	{
		public ProductUserId ProductUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AccountId
		{
			[IsReadOnly]
			get;
			set; }

		public ExternalAccountType AccountIdType
		{
			[IsReadOnly]
			get;
			set; }

		public DateTimeOffset? LastLoginTime
		{
			[IsReadOnly]
			get;
			set; }
	}
}
