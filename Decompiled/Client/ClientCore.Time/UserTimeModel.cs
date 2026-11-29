using Framework.Core.Now;

namespace ClientCore.Time;

public class UserTimeModel
{
	private const float _valueInTimeChangeSpeed = 0.5f;

	public ISetNow ServerNow { get; }

	public ClientServerShiftModel ShiftModel { get; }

	public UserTimeModel(INow now)
	{
	}
}
