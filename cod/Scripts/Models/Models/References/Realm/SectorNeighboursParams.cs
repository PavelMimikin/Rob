using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class SectorNeighboursParams
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<SectorDescription>> _003CNeighboursLazy_003Ek__BackingField;

		public Lazy<IReadOnlyList<SectorDescription>> NeighboursLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CNeighboursLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyList<SectorDescription> Neighbours
		{
			get
			{
				return null;
			}
		}

		public SectorNeighboursParams(Lazy<IReadOnlyList<SectorDescription>> neighboursLazy)
		{
		}
	}
}
