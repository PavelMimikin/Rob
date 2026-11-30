using Inputs;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

namespace Game.Device
{
	public class InputDeviceResolver
	{
		private readonly DeviceModel _deviceModel;

		private readonly InputActions _inputActions;

		private readonly InputUser _inputUser;

		public InputDeviceResolver(DeviceModel deviceModel, InputActions inputActions)
		{
		}

		public bool HasDevice()
		{
			return false;
		}

		private bool CheckCorrectDevices(DeviceId deviceId, out InputDevice[] devices)
		{
			devices = null;
			return false;
		}

		private InputDevice[] GetNeedDevices(DeviceId deviceId)
		{
			return null;
		}

		private void SetDevices(DeviceId deviceId, InputDevice[] devices)
		{
		}

		private void OnDeviceChange(InputDevice inputDevice, InputDeviceChange inputDeviceChange)
		{
		}

		public void Clear()
		{
		}
	}
}
