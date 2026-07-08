namespace Fundamentals;

public static class Utilities: object
{
	public static void WriteEmptyLines(int count)
	{
		for (int intIndex = 0; intIndex < count; intIndex++)
		{
			System.Console.Write(System.Environment.NewLine);
		}
	}
}
