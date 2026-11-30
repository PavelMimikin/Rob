using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem.LowLevel
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 29)]
	public struct DeltaStateEvent : IInputEventTypeInfo
	{
		public const int Type = 1145852993;

		[FieldOffset(0)]
		public InputEvent baseEvent;

		[FieldOffset(20)]
		public FourCC stateFormat;

		[FieldOffset(24)]
		public uint stateOffset;

		[FieldOffset(28)]
		internal unsafe fixed byte stateData[1];

		public uint deltaStateSizeInBytes
		{
			get
			{
				return 0u;
			}
		}

		public unsafe void* deltaState
		{
			get
			{
				return null;
			}
		}

		public FourCC typeStatic
		{
			get
			{
				return default(FourCC);
			}
		}

		public InputEventPtr ToEventPtr()
		{
			return default(InputEventPtr);
		}

		public unsafe static DeltaStateEvent* From(InputEventPtr ptr)
		{
			return null;
		}

		internal unsafe static DeltaStateEvent* FromUnchecked(InputEventPtr ptr)
		{
			return null;
		}

		public static NativeArray<byte> From(InputControl control, out InputEventPtr eventPtr, Allocator allocator = (Allocator)2)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			eventPtr = default(InputEventPtr);
			return default(NativeArray<byte>);
		}
	}
}
