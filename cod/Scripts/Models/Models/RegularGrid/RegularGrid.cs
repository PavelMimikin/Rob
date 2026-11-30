using System;
using System.Collections.Generic;
using System.Numerics;

namespace Models.RegularGrid
{
	public class RegularGrid : IRegularGrid
	{
		private class RegularGridCell
		{
			public readonly int X;

			public readonly int Y;

			public readonly HashSet<int> Items;

			public int ItemsCount;

			public RegularGridCell(int x, int y)
			{
			}
		}

		private readonly RegularGridCell[] _cells;

		private readonly Dictionary<int, RegularGridCell> _items;

		private readonly float _cellSizeModifier;

		private readonly int _sizeX;

		private readonly int _sizeY;

		private readonly int _cellSize;

		private readonly float _startX;

		private readonly float _startY;

		private bool _isCanFindNewEntities;

		public int SizeX
		{
			get
			{
				return 0;
			}
		}

		public int SizeY
		{
			get
			{
				return 0;
			}
		}

		public int CellSize
		{
			get
			{
				return 0;
			}
		}

		public float StartX
		{
			get
			{
				return 0f;
			}
		}

		public float StartY
		{
			get
			{
				return 0f;
			}
		}

		public bool IsCanFindNewEntities
		{
			get
			{
				return false;
			}
		}

		public RegularGrid(Vector3 geometricSize, int cellSize, Vector3 center)
		{
		}

		public bool Contains(int id)
		{
			return false;
		}

		public void Add(int id, float x, float y)
		{
		}

		public void Add(int id, int cellX, int cellY)
		{
		}

		public void Remove(int id)
		{
		}

		public void Update(int id, float x, float y)
		{
		}

		public ValueTuple<int, int> GetItemCellIndexes(int id)
		{
			return default(ValueTuple<int, int>);
		}

		public void Find(float x, float y, float radius, List<int> searchResult)
		{
		}

		public void Find(float minX, float minY, float maxX, float maxY, List<int> searchResult)
		{
		}

		public void Find(int minCellX, int minCellY, int maxCellX, int maxCellY, List<int> searchResult)
		{
		}

		private void MarkCanFindNewEntities()
		{
		}

		public void ClearCanFindNewEntitiesFlag()
		{
		}

		public ValueTuple<int, int> GetCellIndexes(float x, float y)
		{
			return default(ValueTuple<int, int>);
		}

		public ValueTuple<int, int, int, int> GetCellsBounds(int cellX, int cellY, int radius)
		{
			return default(ValueTuple<int, int, int, int>);
		}

		public ValueTuple<float, float, float, float> GetCoordsBounds(int cellX, int cellY, int radius)
		{
			return default(ValueTuple<float, float, float, float>);
		}

		private int GetCellIndex(float position, float start, int cellsCount)
		{
			return 0;
		}
	}
}
