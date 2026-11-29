using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Tattoo;

namespace Models.ReferencesProject.Descriptions.Character.Tattoo;

public static class TattooDescriptions
{
	private static readonly Enum<TattooDescription> _enum;

	public static ReadOnlyEnum<TattooDescription> Enum => null;

	public static TattooDescription NoTattoo { get; }

	public static TattooDescription Set0 { get; }

	private static TattooDescription New(string id, bool isAvailable, bool isHidden, IReadOnlyList<int> gradeImprisonmentYears, bool noTattoo = false)
	{
		return null;
	}
}
