using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Explicit)]
	internal struct AttributeDataValueInternal : IGettable<AttributeDataValue, AttributeType>, ISettable<AttributeDataValue>, IDisposable
	{
		[FieldOffset(0)]
		private long m_AsInt64;

		[FieldOffset(0)]
		private double m_AsDouble;

		[FieldOffset(0)]
		private int m_AsBool;

		[FieldOffset(0)]
		private IntPtr m_AsUtf8;

		public void Get(out AttributeDataValue other, AttributeType enumValue, int? arrayLength)
		{
			other = default(AttributeDataValue);
		}

		public void Set(ref AttributeDataValue other)
		{
		}

		public void Dispose()
		{
		}
	}
}
