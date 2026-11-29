using System.Collections.Generic;

namespace Models.RegularGrid;

public interface IRegularGrid
{
	int SizeX { get; }

	int SizeY { get; }

	int CellSize { get; }

	float StartX { get; }

	float StartY { get; }

	bool IsCanFindNewEntities { get; }

	bool Contains(int id);

	void Add(int id, float x, float y);

	void Add(int id, int cellX, int cellY);

	void Remove(int id);

	void Update(int id, float x, float y);

	(int, int) GetItemCellIndexes(int id);

	(int, int) GetCellIndexes(float x, float y);

	(int, int, int, int) GetCellsBounds(int cellX, int cellY, int radius);

	(float, float, float, float) GetCoordsBounds(int cellX, int cellY, int radius);

	void Find(float x, float y, float radius, List<int> searchResult);

	void Find(float minX, float minY, float maxX, float maxY, List<int> searchResult);

	void Find(int minCellX, int minCellY, int maxCellX, int maxCellY, List<int> searchResult);

	void ClearCanFindNewEntitiesFlag();
}
