using System;
using Framework.Replication.Data.Primitive;
using Models.References.LootNode;

namespace Models.Models.LootNodeSteps
{
	public class LootNodeStepsModel
	{
		private readonly IPrimitiveData<int> _stepsData;

		private readonly LocationLootNodeDescription _description;

		private int _totalSteps;

		public int Steps
		{
			get
			{
				return 0;
			}
		}

		public int TotalSteps
		{
			get
			{
				return 0;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public LootNodeStepsModel(IPrimitiveData<int> stepsData, LocationLootNodeDescription description)
		{
		}

		public void Take()
		{
		}

		public void Reset(System.Random random)
		{
		}
	}
}
