using System;
using System.Runtime.InteropServices;
using Framework.Core.Either;
using Framework.Core.Unit;

namespace Game.Global.StreamerMode
{
	public class SystemStreamerCaptureBlockClient : IStreamerCaptureBlockClient
	{
		private const uint _displayAffinityNone = 0u;

		private const uint _displayAffinityMonitor = 1u;

		private IntPtr _window;

		public IEither<StreamerSoftwareError, Unit> Connect()
		{
			return null;
		}

		public IEither<StreamerSoftwareError, Unit> SetCaptureAvailable(bool isCaptureAvailable)
		{
			return null;
		}

		private static IEither<StreamerSoftwareError, Unit> Fail(StreamerSoftwareError.ErrorType type, string message)
		{
			return null;
		}

		[PreserveSig]
		private static extern IntPtr GetActiveWindow();

		[PreserveSig]
		private static extern bool SetWindowDisplayAffinity(IntPtr window, uint affinity);
	}
}
