using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LocalRTCOptions
	{
		public uint Flags
		{
			[IsReadOnly]
			get;
			set; }

		public bool UseManualAudioInput
		{
			[IsReadOnly]
			get;
			set; }

		public bool UseManualAudioOutput
		{
			[IsReadOnly]
			get;
			set; }

		public bool LocalAudioDeviceInputStartsMuted
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr Reserved
		{
			[IsReadOnly]
			get;
			set; }
	}
}
