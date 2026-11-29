using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Arrest;

public class ArrestStateDescription : EnumItem
{
	private static readonly Enum<ArrestStateDescription> _enum;

	public static ReadOnlyEnum<ArrestStateDescription> Enum => null;

	public static ArrestStateDescription Handcuff { get; }

	public static ArrestStateDescription Arresting { get; }

	public static ArrestStateDescription ArrestingFromKnockout { get; }

	public static ArrestStateDescription GettingUp { get; }

	public static ArrestStateDescription Arrested { get; }

	public static ArrestStateDescription Bribed { get; }

	private ArrestStateDescription(string id)
		: base(null, 0)
	{
	}
}
