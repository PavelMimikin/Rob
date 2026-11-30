using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Tattoo;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.GlobalProgression
{
	[BinarySerializable]
	public class ImprisonmentAwardSetDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<TattooDescription> _003CTattooDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<ImprisonmentAwardSectionDescription> _003CSectionsList_003Ek__BackingField;

		public Func<TattooDescription> TattooDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CTattooDescriptionFunc_003Ek__BackingField;
			}
		}

		public TattooDescription TattooDescription
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<ImprisonmentAwardSectionDescription> SectionsList
		{
			[CompilerGenerated]
			get
			{
				return _003CSectionsList_003Ek__BackingField;
			}
		}

		public ImprisonmentAwardSetDescription(string id, int index, IReadOnlyList<ImprisonmentAwardSectionDescription> sectionsList, Func<TattooDescription> tattooDescriptionFunc)
			: base(null, 0)
		{
		}
	}
}
