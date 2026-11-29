using Models.Data.SettingsOverride.Cars;

namespace Models.Models.CarPhysicsDragSettingsOverride;

public class CarPhysicsDragSettingsOverrideModel
{
	private readonly CarPhysicsDragSettingsOverrideData _data;

	public bool OverrideEnabled => false;

	public float NotFullGroundedAngularDrag => 0f;

	public float FullGroundedAngularDragZ => 0f;

	public CarPhysicsDragSettingsOverrideModel(CarPhysicsDragSettingsOverrideData data)
	{
	}

	public void SetOverrideData(float notFullGroundedAngularDrag, float fullGroundedAngularDragZ)
	{
	}
}
