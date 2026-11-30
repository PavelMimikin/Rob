using Framework.Replication.Enum;
using Models.References.MetalDetector;

namespace Models.Replication.EntityStreamReader
{
	public class MetalDetectorEntityStreamReader : LocationEntityStreamReader<LocationMetalDetectorDescription>
	{
		public MetalDetectorEntityStreamReader(ReadOnlyEnum<LocationMetalDetectorDescription> @enum)
			: base((ReadOnlyEnum<LocationMetalDetectorDescription>)null)
		{
		}

		protected override int GetEntityId(LocationMetalDetectorDescription description)
		{
			return 0;
		}
	}
}
