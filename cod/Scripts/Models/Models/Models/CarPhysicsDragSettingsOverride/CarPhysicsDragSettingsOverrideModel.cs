using Models.Data.SettingsOverride.Cars;

namespace Models.Models.CarPhysicsDragSettingsOverride
{
	public class CarPhysicsDragSettingsOverrideModel
	{
		private readonly CarPhysicsDragSettingsOverrideData _data;

		public bool OverrideEnabled
		{
			get
			{
				return false;
			}
		}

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

		public CarPhysicsDragSettingsOverrideModel(CarPhysicsDragSettingsOverrideData data)
		{
		}

		public void SetOverrideData(float notFullGroundedAngularDrag, float fullGroundedAngularDragZ)
		{
		}
	}
}
