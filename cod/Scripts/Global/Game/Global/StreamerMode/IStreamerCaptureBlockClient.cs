using Framework.Core.Either;
using Framework.Core.Unit;

namespace Game.Global.StreamerMode
{
	public interface IStreamerCaptureBlockClient
	{
		IEither<StreamerSoftwareError, Unit> Connect();

		IEither<StreamerSoftwareError, Unit> SetCaptureAvailable(bool isCaptureAvailable);
	}
}
