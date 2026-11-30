using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem.LowLevel
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	public struct InputDeviceCommand : IInputDeviceCommandInfo
	{
		internal const int kBaseCommandSize = 8;

		public const int BaseCommandSize = 8;

		public const long GenericFailure = -1L;

		public const long GenericSuccess = 1L;

		[FieldOffset(0)]
		public FourCC type;

		[FieldOffset(4)]
		public int sizeInBytes;

		public int payloadSizeInBytes
		{
			get
			{
				return 0;
			}
		}

		public unsafe void* payloadPtr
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

		public InputDeviceCommand(FourCC type, int sizeInBytes = 8)
		{
			this.type = default(FourCC);
			this.sizeInBytes = 0;
		}

		public static NativeArray<byte> AllocateNative(FourCC type, int payloadSize)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(NativeArray<byte>);
		}
	}
}
