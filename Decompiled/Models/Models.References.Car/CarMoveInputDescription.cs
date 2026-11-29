using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Car;

public class CarMoveInputDescription : EnumItem
{
	public const long CarDriverLookStateCooldown = 750L;

	private static readonly Enum<CarMoveInputDescription> _enum;

	public static ReadOnlyEnum<CarMoveInputDescription> Enum => null;

	public static CarMoveInputDescription Forward { get; }

	public static CarMoveInputDescription Backward { get; }

	public static CarMoveInputDescription Neutral { get; }

	public static CarMoveInputDescription Burnout { get; }

	private CarMoveInputDescription(string id)
		: base(null, 0)
	{
	}
}
