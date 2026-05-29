using Godot;

public partial class Fibonacci : Node
{
	public override void _Ready()
	{
		GD.Print(FibonacciTab(10)); // Output: 55
	}

	private int FibonacciTab(int n)
	{
		if (n <= 1) return n;

		int[] fib = new int[n + 1];
		fib[0] = 0;
		fib[1] = 1;

		for (int i = 2; i <= n; i++)
		{
			fib[i] = fib[i - 1] + fib[i - 2];
			GD.Print($"{fib[i - 1]} + {fib[i - 2]} = {fib[i]}"); // Print the intermediate sums

		}

		return fib[n];
	}
}
