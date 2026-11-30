using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.DefenseBlock;
using Models.References.KinematicObject;
using References.Attributes;

namespace Models.References.SettlementDatabaseEntity
{
	[BinarySerializable]
	public class SettlementDatabaseEntitiesDescription
	{
		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription>> _003CKinematicObjectsControllersLazy_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<string, LocationDefenseBlockDescription>> _003CDefenseBlocksLazy_003Ek__BackingField;

		public Lazy<IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription>> KinematicObjectsControllersLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllersLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription> KinematicObjectsControllers
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<string, LocationDefenseBlockDescription>> DefenseBlocksLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlocksLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<string, LocationDefenseBlockDescription> DefenseBlocks
		{
			get
			{
				return null;
			}
		}

		public SettlementDatabaseEntitiesDescription(Lazy<IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription>> kinematicObjectsControllersLazy, Lazy<IReadOnlyDictionary<string, LocationDefenseBlockDescription>> defenseBlocksLazy)
		{
		}

		public static SettlementDatabaseEntitiesDescription New(IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, IReadOnlyDictionary<string, LocationDefenseBlockDescription> defenseBlocks)
		{
			return null;
		}
	}
}
