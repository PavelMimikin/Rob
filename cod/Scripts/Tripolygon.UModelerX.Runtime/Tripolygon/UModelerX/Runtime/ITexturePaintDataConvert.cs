namespace Tripolygon.UModelerX.Runtime
{
	public interface ITexturePaintDataConvert
	{
		TexturePaintData ConvertPaintData { get; set; }

		int ConvertHistroyCurrent { get; set; }

		int ConvertHistroyAfter { get; set; }
	}
}
