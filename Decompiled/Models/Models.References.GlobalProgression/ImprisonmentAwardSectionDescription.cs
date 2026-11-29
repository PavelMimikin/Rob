using System.Collections.Generic;
using References.Attributes;

namespace Models.References.GlobalProgression;

[BinarySerializable]
public class ImprisonmentAwardSectionDescription
{
	public int RequiredImprisonmentYears { get; }

	public IReadOnlyList<ImprisonmentAwardItemDescription> ItemsList { get; }

	public ImprisonmentAwardSectionDescription(int requiredImprisonmentYears, IReadOnlyList<ImprisonmentAwardItemDescription> itemsList)
	{
	}
}
