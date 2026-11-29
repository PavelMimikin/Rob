using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars;

public class CarPhysicsDragSettingsOverrideData : CompositeData
{
	public IPrimitiveData<bool> OverrideEnabled { get; }

	public IPrimitiveData<float> NotFullGroundedAngularDrag { get; }

	public IPrimitiveData<float> FullGroundedAngularDragZ { get; }
}
