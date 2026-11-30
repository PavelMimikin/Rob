using System.Runtime.InteropServices;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem.LowLevel
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	public struct SetIMECursorPositionCommand : IInputDeviceCommandInfo
	{
		internal const int kSize = 16;

		[FieldOffset(0)]
		public InputDeviceCommand baseCommand;

		[FieldOffset(8)]
		private Vector2 m_Position;

		public static FourCC Type
		{
			get
			{
				return default(FourCC);
			}
		}

		public Vector2 position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public FourCC typeStatic
		{
			get
			{
				return default(FourCC);
			}
		}

		public static SetIMECursorPositionCommand Create(Vector2 cursorPosition)
		{
			return default(SetIMECursorPositionCommand);
		}
	}
}
