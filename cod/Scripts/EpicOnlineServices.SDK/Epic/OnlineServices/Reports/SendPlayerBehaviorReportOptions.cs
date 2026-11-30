using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Reports
{
	public struct SendPlayerBehaviorReportOptions
	{
		public ProductUserId ReporterUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId ReportedUserId
		{
			[IsReadOnly]
			get;
			set; }

		public PlayerReportsCategory Category
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Message
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String Context
		{
			[IsReadOnly]
			get;
			set; }
	}
}
