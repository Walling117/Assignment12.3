namespace Assignment12._3
{
    internal class Program
    {
        public static string RemoveDuplicates(string s)
        {
            Stack<char> stack = new Stack<char>();
            
            char previous = ' ';
            foreach (char c in s)
            {
                if (c == previous)
                {
                    stack.Pop();
                }
                else
                {
                    stack.Push(c);
                }

                if (stack.Count > 0)
                    previous = stack.Peek();
                else
                    previous = ' ';
            }

            char[] result = new char[stack.Count];
            int count = stack.Count - 1;
            foreach (char c in stack)
            {
                result[count] = c;
                count--;
            }
            return new string(result);
        }
        static void Main(string[] args)
        {
            string input = "abbaca";
            string result = RemoveDuplicates(input);

            Console.WriteLine($"Input: {input}");
            Console.WriteLine($"Output: {result}");
        }
    }
}
