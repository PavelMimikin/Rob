using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogEventParamPair
	{
		public LogEventParamPairParamValue ParamValue
		{
			[IsReadOnly]
			get;
			set; }
	}
}
