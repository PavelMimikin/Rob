using Framework.Replication.Data.Primitive;
using Models.Models.DescriptionModel;
using Models.References.Plot;

namespace Models.Models.LaunderingCable;

public class LaunderingCableModel
{
	private readonly IPrimitiveData<bool> _data;

	public DescriptionModel<LocationPlotLaunderingCableDescription> DescriptionModel { get; }

	public bool IsLaunderingCableBroken => false;

	public LaunderingCableModel(IPrimitiveData<bool> data)
	{
	}

	public void SetBroken(bool isBroken)
	{
	}
}
