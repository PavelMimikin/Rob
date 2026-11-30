using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct RegisterEventOptions
	{
		public uint EventId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String EventName
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonEventType EventType
		{
			[IsReadOnly]
			get;
			set; }

		public RegisterEventParamDef[] ParamDefs
		{
			[IsReadOnly]
			get;
			set; }
	}
}
