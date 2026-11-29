using System;
using System.Collections.Generic;
using Models.References.DefenseBlock;
using Models.References.KinematicObject;
using References.Attributes;

namespace Models.References.SettlementDatabaseEntity;

[BinarySerializable]
public class SettlementDatabaseEntitiesDescription
{
	public Lazy<IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription>> KinematicObjectsControllersLazy { get; }

	public IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription> KinematicObjectsControllers => null;

	public Lazy<IReadOnlyDictionary<string, LocationDefenseBlockDescription>> DefenseBlocksLazy { get; }

	public IReadOnlyDictionary<string, LocationDefenseBlockDescription> DefenseBlocks => null;

	public SettlementDatabaseEntitiesDescription(Lazy<IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription>> kinematicObjectsControllersLazy, Lazy<IReadOnlyDictionary<string, LocationDefenseBlockDescription>> defenseBlocksLazy)
	{
	}

	public static SettlementDatabaseEntitiesDescription New(IReadOnlyDictionary<string, KinematicObjectsControllerEntityDescription> kinematicObjectsControllers, IReadOnlyDictionary<string, LocationDefenseBlockDescription> defenseBlocks)
	{
		return null;
	}
}
