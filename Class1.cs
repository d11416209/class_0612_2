using System;

public class Student
{
	public static string[] names = { "RRR", "HHH" };

	public static string this[int pos]
	{
		get
		{
			return names[pos];
		}
		set
		{
			names[] = value;
		}
	}
}
