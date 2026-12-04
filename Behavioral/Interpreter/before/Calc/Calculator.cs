// Calculator.cs: reads "2 + 3 * 4" from left to right
static class Calculator
{
    public static int Evaluate(string input)
    {
        string[] parts = input.Split(' ');
        int result = int.Parse(parts[0]);
        for (int i = 1; i < parts.Length; i += 2)
        {
            int next = int.Parse(parts[i + 1]);
            result = parts[i] == "+" ? result + next : result * next;
        }
        return result;
    }
}

