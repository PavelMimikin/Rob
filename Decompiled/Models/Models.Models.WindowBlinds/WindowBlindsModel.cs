using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.Models.OpenCloseRequest;
using Models.Models.PrimitiveModel;
using Models.Models.WindowBlindsAffectedColliders;
using Models.Models.WindowBlindsDestroy;
using Models.Models.WindowBlindsInitialize;
using Models.References.WindowBlinds;

namespace Models.Models.WindowBlinds;

public class WindowBlindsModel
{
	public WindowBlindsInitializeModel Initialize { get; }

	public WindowBlindsDestroyModel Destroy { get; }

	public OpenCloseRequestModel OpenCloseRequestModel { get; }

	public IPrimitiveModel<bool> AreBlindsOpenModel { get; }

	public DescriptionModel<LocationWindowBlindsDescription> DescriptionModel { get; }

	public WindowBlindsAffectedCollidersModel AffectedCollidersModel { get; }

	public WindowBlindsModel(IPrimitiveData<bool> areBlindsOpenData)
	{
	}
}
