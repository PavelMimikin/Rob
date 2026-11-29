using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.Rendering;

[Serializable]
[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
public struct BitArray256 : IBitArray
{
	[SerializeField]
	private ulong data1 = 0uL;

	[SerializeField]
	private ulong data2 = 0uL;

	[SerializeField]
	private ulong data3 = 0uL;

	[SerializeField]
	private ulong data4 = 0uL;

	public uint capacity => 0u;

	public bool allFalse => false;

	public bool allTrue => false;

	public string humanizedData => null;

	public bool this[uint index]
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public BitArray256(ulong initValue1, ulong initValue2, ulong initValue3, ulong initValue4)
	{
	}

	public BitArray256(IEnumerable<uint> bitIndexTrue)
	{
	}

	public static BitArray256 operator ~(BitArray256 a)
	{
		return default;
	}

	public static BitArray256 operator |(BitArray256 a, BitArray256 b)
	{
		return default;
	}

	public static BitArray256 operator &(BitArray256 a, BitArray256 b)
	{
		return default;
	}

	public IBitArray BitAnd(IBitArray other)
	{
		return null;
	}

	public IBitArray BitOr(IBitArray other)
	{
		return null;
	}

	public IBitArray BitNot()
	{
		return null;
	}

	public static bool operator ==(BitArray256 a, BitArray256 b)
	{
		return false;
	}

	public static bool operator !=(BitArray256 a, BitArray256 b)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
