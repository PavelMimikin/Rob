using Framework.Replication.Data.Primitive;
using Models.Models.InteractableObjectOpened;
using Models.References;

namespace Models.Models.CopEquipBox;

public class CopEquipBoxModel
{
	public LocationCopEquipBoxDescription Description { get; }

	public InteractableObjectOpenedModel OpenedModel { get; }

	public CopEquipBoxModel(LocationCopEquipBoxDescription description, IPrimitiveData<bool> data)
	{
	}
}
