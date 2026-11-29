namespace UnityEngine.InputSystem.XR.Haptics;

public struct HapticCapabilities
{
	public uint numChannels { get; } = 0u;

	public bool supportsImpulse { get; } = false;

	public bool supportsBuffer { get; } = false;

	public uint frequencyHz { get; } = 0u;

	public uint maxBufferSize { get; } = 0u;

	public uint optimalBufferSize { get; } = 0u;

	public HapticCapabilities(uint numChannels, bool supportsImpulse, bool supportsBuffer, uint frequencyHz, uint maxBufferSize, uint optimalBufferSize)
	{
	}

	public HapticCapabilities(uint numChannels, uint frequencyHz, uint maxBufferSize)
	{
	}
}
