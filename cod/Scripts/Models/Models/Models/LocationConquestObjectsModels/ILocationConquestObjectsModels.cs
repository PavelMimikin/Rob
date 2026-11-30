using Models.Models.LocationConquestObjects;
using Models.References.Location;

namespace Models.Models.LocationConquestObjectsModels
{
	public interface ILocationConquestObjectsModels
	{
		LocationConquestObjectsModel this[LocationDescription location] { get; }
	}
}
