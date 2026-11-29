using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Tattoo;

[BinarySerializable]
public class TattooDescription : MyEnumItem
{
	public IReadOnlyList<int> GradeImprisonmentYears { get; }

	public bool IsAvailable { get; }

	public bool IsHidden { get; }

	public bool NoTattoo { get; }

	public int MaxGrade => 0;

	public TattooDescription(string id, int index, bool isAvailable, bool isHidden, IReadOnlyList<int> gradeImprisonmentYears, bool noTattoo)
		: base(null, 0)
	{
	}
}
