using Core;
using Framework.Core.Identified;

namespace Game.Global.SkinCenter.ViewDescriptions.Base
{
	public abstract class SkinCenterCellViewDescriptions<TKey, TValue> : ViewDescriptions<TKey, TValue> where TKey : IIdentified where TValue : ISkinCenterCellViewDescription
	{
	}
}
