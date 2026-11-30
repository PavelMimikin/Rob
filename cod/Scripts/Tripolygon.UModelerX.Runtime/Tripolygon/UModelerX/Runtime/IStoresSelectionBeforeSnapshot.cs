namespace Tripolygon.UModelerX.Runtime
{
	public interface IStoresSelectionBeforeSnapshot
	{
		bool HasSelectionBeforeSnapshot { get; }

		void RestoreBeforeToLayer(TexturePaintData data);
	}
}
