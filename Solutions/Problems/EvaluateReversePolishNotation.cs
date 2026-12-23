using Solutions.Models;

namespace Solutions.Problems;

public class EvaluateReversePolishNotationSolution
{
    /// <summary>
    /// Evaluates the expression by copying its tokens into a list and repeatedly replacing
    /// the first operator and its two preceding operands with the result.
    /// <para>
    /// Worst-case time is O(n²) because each reduction can scan and shift O(n) tokens.
    /// Auxiliary space is O(n). Here, n is the number of tokens.
    /// </para>
    /// </summary>
    /// <param name="tokens">Array of tokens representing the RPN expression.</param>
    /// <returns>The result of evaluating the RPN expression.</returns>
    public int EvalRPNBruteForce(string[] tokens)
    {
        List<string> tokenList = [.. tokens];

        while (tokenList.Count > 1)
            for (int i = 0; i < tokenList.Count; i++)
                if (tokenList[i] is "+" or "-" or "*" or "/")
                {
                    (int left, int right) = (
                        int.Parse(tokenList[i - 2]),
                        int.Parse(tokenList[i - 1])
                    );

                    int result = tokenList[i] switch
                    {
                        "+" => left + right,
                        "-" => left - right,
                        "*" => left * right,
                        "/" => left / right,
                        _ => throw new InvalidOperationException("Invalid operator"),
                    };

                    tokenList.RemoveRange(i - 2, 3);
                    tokenList.Insert(i - 2, result.ToString());
                    break;
                }

        return int.Parse(tokenList[0]);
    }

    /// <summary>
    /// Evaluates the expression by traversing a doubly linked list from left to right.
    /// Replaces each operator with its result and relinks the list to bypass its two operands.
    /// <para>
    /// Time is O(n). Auxiliary space is O(n) for the linked list.
    /// Here, n is the number of tokens.
    /// </para>
    /// </summary>
    /// <param name="tokens">Array of tokens representing the RPN expression.</param>
    /// <returns>The result of evaluating the RPN expression.</returns>
    public int EvalRPNDoublyLinkedList(string[] tokens)
    {
        var current = ListNode<string>.FromArray(tokens);

        while (current is not null)
        {
            if (current.Value is "+" or "-" or "*" or "/")
            {
                var rightNode = current.Prev!;
                var leftNode = rightNode.Prev!;
                var before = leftNode.Prev;

                (int left, int right) = (int.Parse(leftNode.Value!), int.Parse(rightNode.Value!));

                int result = current.Value switch
                {
                    "+" => left + right,
                    "-" => left - right,
                    "*" => left * right,
                    "/" => left / right,
                    _ => throw new InvalidOperationException("Invalid operator"),
                };

                current.Value = result.ToString();
                current.Prev = before;
                before?.Next = current;
            }

            if (current.Next is null)
                break;

            current = current.Next;
        }

        return int.Parse(current!.Value!);
    }

    /// <summary>
    /// Evaluates the expression backward with a shared index, recursively evaluating
    /// the right operand before the left operand at each operator.
    /// <para>
    /// Time is O(n). Auxiliary space is O(h) for the recursion stack.
    /// Here, n is the number of tokens and h is the expression tree height, which can reach O(n).
    /// </para>
    /// </summary>
    public int EvalRPNRecursive(string[] tokens)
    {
        int Evaluate(ref int index)
        {
            string token = tokens[index--];
            if (token is "+" or "-" or "*" or "/")
            {
                int right = Evaluate(ref index);
                int left = Evaluate(ref index);
                return token switch
                {
                    "+" => left + right,
                    "-" => left - right,
                    "*" => left * right,
                    "/" => left / right,
                    _ => throw new InvalidOperationException("Invalid operator"),
                };
            }
            return int.Parse(token);
        }

        int i = tokens.Length - 1;
        return Evaluate(ref i);
    }

    /// <summary>
    /// Evaluates the expression from left to right by pushing numbers onto a stack.
    /// At each operator, pops the right operand and then the left operand and pushes the result.
    /// <para>
    /// Time is O(n). Auxiliary space is O(n).
    /// Here, n is the number of tokens.
    /// </para>
    /// </summary>
    /// <param name="tokens">Array of tokens representing the RPN expression.</param>
    /// <returns>The result of evaluating the RPN expression.</returns>
    public int EvalRPN(string[] tokens)
    {
        Stack<int> stack = [];

        int Apply(Func<int, int, int> operation)
        {
            int right = stack.Pop();
            int left = stack.Pop();
            return operation(left, right);
        }

        foreach (string token in tokens)
        {
            stack.Push(
                token switch
                {
                    "+" => Apply((left, right) => left + right),
                    "-" => Apply((left, right) => left - right),
                    "*" => Apply((left, right) => left * right),
                    "/" => Apply((left, right) => left / right),
                    _ => int.Parse(token),
                }
            );
        }

        return stack.Pop();
    }
}
