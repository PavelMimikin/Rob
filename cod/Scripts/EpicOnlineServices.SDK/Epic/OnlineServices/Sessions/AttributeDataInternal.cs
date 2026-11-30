using System;

namespace Epic.OnlineServices.Sessions
{
	internal struct AttributeDataInternal : IGettable<AttributeData>, ISettable<AttributeData>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private AttributeDataValueInternal m_Value;

		private AttributeType m_ValueType;

		public void Get(out AttributeData other)
		{
			other = default(AttributeData);
		}

		public void Set(ref AttributeData other)
		{
		}

		public void Dispose()
		{
		}
	}
}
