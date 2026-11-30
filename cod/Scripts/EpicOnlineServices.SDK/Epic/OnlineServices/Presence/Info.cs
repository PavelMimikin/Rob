using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct Info
	{
		public Status Status
		{
			[IsReadOnly]
			get;
			set; }

		public EpicAccountId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ProductId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ProductVersion
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Platform
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String RichText
		{
			[IsReadOnly]
			get;
			set; }

		public DataRecord[] Records
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ProductName
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String IntegratedPlatform
		{
			[IsReadOnly]
			get;
			set; }
	}
}
