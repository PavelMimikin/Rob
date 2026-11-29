using System;
using System.Collections.Generic;
using Models.References.Tattoo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.GlobalProgression;

[BinarySerializable]
public class ImprisonmentAwardSetDescription : MyEnumItem
{
	public Func<TattooDescription> TattooDescriptionFunc { get; }

	public TattooDescription TattooDescription => null;

	public IReadOnlyList<ImprisonmentAwardSectionDescription> SectionsList { get; }

	public ImprisonmentAwardSetDescription(string id, int index, IReadOnlyList<ImprisonmentAwardSectionDescription> sectionsList, Func<TattooDescription> tattooDescriptionFunc)
		: base(null, 0)
	{
	}
}
