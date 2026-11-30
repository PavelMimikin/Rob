using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct RegisterEventParamDefInternal : ISettable<RegisterEventParamDef>, IDisposable
	{
		private IntPtr m_ParamName;

		private AntiCheatCommonEventParamType m_ParamType;

		public void Set(ref RegisterEventParamDef other)
		{
		}

		public void Dispose()
		{
		}
	}
}
