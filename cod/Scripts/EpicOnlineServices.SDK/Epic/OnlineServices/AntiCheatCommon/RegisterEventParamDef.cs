using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct RegisterEventParamDef
	{
		public Utf8String ParamName
		{
			[IsReadOnly]
			get;
			set; }

		public AntiCheatCommonEventParamType ParamType
		{
			[IsReadOnly]
			get;
			set; }
	}
}
