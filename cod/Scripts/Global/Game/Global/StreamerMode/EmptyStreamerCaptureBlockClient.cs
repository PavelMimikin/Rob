using Framework.Core.Either;
using Framework.Core.Unit;

namespace Game.Global.StreamerMode
{
	public class EmptyStreamerCaptureBlockClient : IStreamerCaptureBlockClient
	{
		public IEither<StreamerSoftwareError, Unit> Connect()
		{
			return null;
		}

		public IEither<StreamerSoftwareError, Unit> SetCaptureAvailable(bool isCaptureAvailable)
		{
			return null;
		}

		private static IEither<StreamerSoftwareError, Unit> Success()
		{
			return null;
		}
	}
}
