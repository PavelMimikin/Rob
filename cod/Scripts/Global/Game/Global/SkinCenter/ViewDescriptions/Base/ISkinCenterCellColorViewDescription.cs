using Framework.Core.Identified;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Base
{
	public interface ISkinCenterCellColorViewDescription : IIdentified
	{
		Color IconColor { get; }
	}
}
