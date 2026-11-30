using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class SectorNeighboursWithParams
	{
		[CompilerGenerated]
		private readonly Func<SectorDescription> _003CSectorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SectorNeighboursParams _003CSectorNeighboursParams_003Ek__BackingField;

		public Func<SectorDescription> SectorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorFunc_003Ek__BackingField;
			}
		}

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public SectorNeighboursParams SectorNeighboursParams
		{
			[CompilerGenerated]
			get
			{
				return _003CSectorNeighboursParams_003Ek__BackingField;
			}
		}

		public SectorNeighboursWithParams(Func<SectorDescription> sectorFunc, SectorNeighboursParams sectorNeighboursParams)
		{
		}

		public static SectorNeighboursWithParams New(SectorDescription sector, IReadOnlyList<SectorDescription> neighbours)
		{
			return null;
		}
	}
}
