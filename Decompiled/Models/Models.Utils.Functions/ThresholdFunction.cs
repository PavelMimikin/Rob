namespace Models.Utils.Functions;

public class ThresholdFunction
{
	public (int thresholdSize, int thresholdValue)[] Thresholds { get; }

	public ThresholdFunction((int thresholdSize, int thresholdValue)[] thresholds)
	{
	}

	public int CalculateValue(int input)
	{
		return 0;
	}
}
