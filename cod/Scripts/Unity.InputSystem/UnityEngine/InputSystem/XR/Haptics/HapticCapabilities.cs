using System.Runtime.CompilerServices;

namespace UnityEngine.InputSystem.XR.Haptics
{
	public struct HapticCapabilities
	{
		[CompilerGenerated]
		private readonly uint _003CnumChannels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CsupportsImpulse_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CsupportsBuffer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly uint _003CfrequencyHz_003Ek__BackingField;

		[CompilerGenerated]
		private readonly uint _003CmaxBufferSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly uint _003CoptimalBufferSize_003Ek__BackingField;

		public uint numChannels
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CnumChannels_003Ek__BackingField;
			}
		}

		public bool supportsImpulse
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CsupportsImpulse_003Ek__BackingField;
			}
		}

		public bool supportsBuffer
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CsupportsBuffer_003Ek__BackingField;
			}
		}

		public uint frequencyHz
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CfrequencyHz_003Ek__BackingField;
			}
		}

		public uint maxBufferSize
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CmaxBufferSize_003Ek__BackingField;
			}
		}

		public uint optimalBufferSize
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CoptimalBufferSize_003Ek__BackingField;
			}
		}

		public HapticCapabilities(uint numChannels, bool supportsImpulse, bool supportsBuffer, uint frequencyHz, uint maxBufferSize, uint optimalBufferSize)
		{
			_003CnumChannels_003Ek__BackingField = 0u;
			_003CsupportsImpulse_003Ek__BackingField = false;
			_003CsupportsBuffer_003Ek__BackingField = false;
			_003CfrequencyHz_003Ek__BackingField = 0u;
			_003CmaxBufferSize_003Ek__BackingField = 0u;
			_003CoptimalBufferSize_003Ek__BackingField = 0u;
		}

		public HapticCapabilities(uint numChannels, uint frequencyHz, uint maxBufferSize)
		{
			_003CnumChannels_003Ek__BackingField = 0u;
			_003CsupportsImpulse_003Ek__BackingField = false;
			_003CsupportsBuffer_003Ek__BackingField = false;
			_003CfrequencyHz_003Ek__BackingField = 0u;
			_003CmaxBufferSize_003Ek__BackingField = 0u;
			_003CoptimalBufferSize_003Ek__BackingField = 0u;
		}
	}
}
