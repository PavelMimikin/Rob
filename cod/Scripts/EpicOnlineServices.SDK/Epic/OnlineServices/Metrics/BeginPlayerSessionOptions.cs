using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Metrics
{
	public struct BeginPlayerSessionOptions
	{
		public BeginPlayerSessionOptionsAccountId AccountId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DisplayName
		{
			[IsReadOnly]
			get;
			set; }

		public UserControllerType ControllerType
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String ServerIp
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String GameSessionId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
