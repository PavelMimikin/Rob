using Framework.Replication.Enum;
using Models.References.Container;

namespace Models.ReferencesProject.Descriptions.Container;

public static class ContainerTypeDescriptions
{
	private static readonly Enum<ContainerTypeDescription> _enum;

	public static ReadOnlyEnum<ContainerTypeDescription> Enum => null;

	public static ContainerTypeDescription Safe { get; }

	public static ContainerTypeDescription Cell { get; }

	public static ContainerTypeDescription Cupboard { get; }

	public static ContainerTypeDescription Table { get; }

	public static ContainerTypeDescription Cashbox { get; }

	private static ContainerTypeDescription New(string id)
	{
		return null;
	}
}
