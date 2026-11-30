using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.InteractableObjectOpened;
using Models.References;

namespace Models.Models.CopEquipBox
{
	public class CopEquipBoxModel
	{
		[CompilerGenerated]
		private readonly LocationCopEquipBoxDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractableObjectOpenedModel _003COpenedModel_003Ek__BackingField;

		public LocationCopEquipBoxDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public InteractableObjectOpenedModel OpenedModel
		{
			[CompilerGenerated]
			get
			{
				return _003COpenedModel_003Ek__BackingField;
			}
		}

		public CopEquipBoxModel(LocationCopEquipBoxDescription description, IPrimitiveData<bool> data)
		{
		}
	}
}
