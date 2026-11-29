using System;
using UnityEngine;

public class AkChannelEmitterArray : IDisposable
{
	private struct NativeAkChannelEmitter
	{
		public Vector3 orientationFront;

		public Vector3 orientationTop;

		public double position_x;

		public double position_y;

		public double position_z;

		public uint uInputChannels;
	}

	public IntPtr m_Buffer;

	private uint m_MaxCount;

	private static readonly int NativeStructSize;

	private static readonly int OffFront;

	private static readonly int OffTop;

	private static readonly int OffPosX;

	private static readonly int OffPosY;

	private static readonly int OffPosZ;

	private static readonly int OffMask;

	public uint Count { get; private set; }

	public AkChannelEmitterArray(uint in_Count)
	{
	}

	public void Dispose()
	{
	}

	~AkChannelEmitterArray()
	{
	}

	public void Reset()
	{
	}

	public void Add(AkVector64 in_Pos, Vector3 in_Forward, Vector3 in_Top, uint in_ChannelMask)
	{
	}
}
