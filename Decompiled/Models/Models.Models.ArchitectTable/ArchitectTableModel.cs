using System.Collections.Generic;
using Models.Models.ArchitectTableDestroy;
using Models.Models.ArchitectTableInitialize;
using Models.Physics.PhysicsBodies;
using Models.References.Plot;

namespace Models.Models.ArchitectTable;

public class ArchitectTableModel
{
	public int Id => 0;

	public ArchitectTableDescription Description { get; }

	public ArchitectTableInitializeModel InitializeModel { get; }

	public ArchitectTableDestroyModel DestroyModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public ArchitectTableModel(ArchitectTableDescription description)
	{
	}
}
