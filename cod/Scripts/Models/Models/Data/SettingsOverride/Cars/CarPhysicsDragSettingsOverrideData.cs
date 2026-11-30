using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Cars
{
	public class CarPhysicsDragSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003COverrideEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CNotFullGroundedAngularDrag_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CFullGroundedAngularDragZ_003Ek__BackingField;

		public IPrimitiveData<bool> OverrideEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003COverrideEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> NotFullGroundedAngularDrag
		{
			[CompilerGenerated]
			get
			{
				return _003CNotFullGroundedAngularDrag_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> FullGroundedAngularDragZ
		{
			[CompilerGenerated]
			get
			{
				return _003CFullGroundedAngularDragZ_003Ek__BackingField;
			}
		}
	}
}
