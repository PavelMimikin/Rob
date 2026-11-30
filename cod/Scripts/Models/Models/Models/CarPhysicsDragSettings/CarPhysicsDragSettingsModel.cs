using Models.Models.CarPhysicsDragSettingsOverride;
using Models.References.Car;

namespace Models.Models.CarPhysicsDragSettings
{
	public class CarPhysicsDragSettingsModel
	{
		private readonly CarPhysicsDragDescription _physicsDragDescription;

		private readonly CarPhysicsDragSettingsOverrideModel _overrideModel;

		public float NotFullGroundedAngularDrag
		{
			get
			{
				return 0f;
			}
		}

		public float FullGroundedAngularDragZ
		{
			get
			{
				return 0f;
			}
		}

		public CarPhysicsDragSettingsModel(CarPhysicsDragDescription physicsDragDescription, CarPhysicsDragSettingsOverrideModel overrideModel)
		{
		}
	}
}
