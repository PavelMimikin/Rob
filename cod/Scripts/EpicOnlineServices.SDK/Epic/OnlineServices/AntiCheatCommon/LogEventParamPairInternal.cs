using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogEventParamPairInternal : ISettable<LogEventParamPair>, IDisposable
	{
		private AntiCheatCommonEventParamType m_ParamValueType;

		private LogEventParamPairParamValueInternal m_ParamValue;

		public void Set(ref LogEventParamPair other)
		{
		}

		public void Dispose()
		{
		}
	}
}
