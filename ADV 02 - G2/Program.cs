namespace ADV_02___G2
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;

    namespace ADV_01___G1
    {
        public static class SortingUtilities
        {
            public static void OptimizedBubbleSort(int[] arr)
            {
                int n = arr.Length;
                bool swapped;
                for (int i = 0; i < n - 1; i++)
                {
                    swapped = false;
                    for (int j = 0; j < n - 1 - i; j++)
                    {
                        if (arr[j] > arr[j + 1])
                        {
                            int temp = arr[j];
                            arr[j] = arr[j + 1];
                            arr[j + 1] = temp;
                            swapped = true;
                        }
                    }

                    if (!swapped)
                    {
                        Console.WriteLine($"Array sorted early at iteration {i + 1}");
                        break;
                    }
                }
            }
        }

        public static class ArrayUtilities
        {
            public static void ReverseArrayListInPlace(ArrayList list)
            {
                if (list == null) return;

                int left = 0;
                int right = list.Count - 1;

                while (left < right)
                {
                    object temp = list[left];
                    list[left] = list[right];
                    list[right] = temp;

                    left++;
                    right--;
                }
            }

            public static void RemoveOddNumbers(ArrayList list)
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i] is int num && num % 2 != 0)
                    {
                        list.RemoveAt(i);
                    }
                }
            }

            public static ArrayList FindSublistWithSum(ArrayList list, int targetSum)
            {
                int currentSum = 0;
                int start = 0;

                for (int end = 0; end < list.Count; end++)
                {
                    currentSum += (int)list[end];

                    while (currentSum > targetSum && start <= end)
                    {
                        currentSum -= (int)list[start];
                        start++;
                    }

                    if (currentSum == targetSum)
                    {
                        ArrayList result = new ArrayList();
                        for (int i = start; i <= end; i++)
                        {
                            result.Add(list[i]);
                        }
                        return result;
                    }
                }

                return null;
            }
        }

        public static class QueryHandler
        {
            public static void HandleQueries()
            {
                Console.WriteLine("Enter Size of array and number of queries (e.g., '3 3'):");
                string[] firstLine = Console.ReadLine().Split(' ');
                int size = int.Parse(firstLine[0]);
                int numQueries = int.Parse(firstLine[1]);

                Console.WriteLine($"Enter {size} numbers for the array (e.g., '11 5 3'):");
                string[] arrStrings = Console.ReadLine().Split(' ');
                int[] arr = new int[size];
                for (int i = 0; i < size; i++)
                {
                    arr[i] = int.Parse(arrStrings[i]);
                }

                Console.WriteLine($"Enter {numQueries} queries, one per line:");
                for (int q = 0; q < numQueries; q++)
                {
                    int x = int.Parse(Console.ReadLine());
                    int count = 0;
                    foreach (int num in arr)
                    {
                        if (num > x)
                        {
                            count++;
                        }
                    }
                    Console.WriteLine(count);
                }
            }
        }

        public static class PalindromeChecker
        {
            public static bool IsPalindrome(int[] arr)
            {
                int left = 0;
                int right = arr.Length - 1;

                while (left < right)
                {
                    if (arr[left] != arr[right])
                    {
                        return false;
                    }
                    left++;
                    right--;
                }
                return true;
            }
        }

        public static class QueueUtilities
        {
            public static void ReverseQueue<T>(Queue<T> queue)
            {
                Stack<T> stack = new Stack<T>();

                while (queue.Count > 0)
                {
                    stack.Push(queue.Dequeue());
                }

                while (stack.Count > 0)
                {
                    queue.Enqueue(stack.Pop());
                }
            }

            public static void ReverseFirstK(Queue<int> queue, int k)
            {
                if (k < 0 || k > queue.Count)
                {
                    Console.WriteLine("Invalid K value");
                    return;
                }

                Stack<int> stack = new Stack<int>();

                for (int i = 0; i < k; i++)
                {
                    stack.Push(queue.Dequeue());
                }

                while (stack.Count > 0)
                {
                    queue.Enqueue(stack.Pop());
                }

                int remaining = queue.Count - k;
                for (int i = 0; i < remaining; i++)
                {
                    queue.Enqueue(queue.Dequeue());
                }
            }

            public static Queue CreateMixedTypeQueue()
            {
                Queue queue = new Queue();
                queue.Enqueue(1);
                queue.Enqueue("Apple");
                queue.Enqueue(5.28);
                return queue;
            }
        }

        public static class StackUtilities
        {
            public static void SearchInStack(Stack<int> stack, int target)
            {
                int count = 0;
                bool found = false;
                Stack<int> tempStack = new Stack<int>();

                while (stack.Count > 0)
                {
                    int item = stack.Pop();
                    tempStack.Push(item);
                    count++;

                    if (item == target)
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                }
                else
                {
                    Console.WriteLine("Target was not found");
                }

                while (tempStack.Count > 0)
                {
                    stack.Push(tempStack.Pop());
                }
            }

            public static bool IsBalanced(string expression)
            {
                Stack<char> stack = new Stack<char>();
                Dictionary<char, char> brackets = new Dictionary<char, char>
            {
                { '(', ')' },
                { '{', '}' },
                { '[', ']' }
            };

                foreach (char c in expression)
                {
                    if (brackets.ContainsKey(c))
                    {
                        stack.Push(c);
                    }
                    else if (brackets.ContainsValue(c))
                    {
                        if (stack.Count == 0 || brackets[stack.Pop()] != c)
                        {
                            return false;
                        }
                    }
                }

                return stack.Count == 0;
            }
        }

        public static class ArrayOperations
        {
            public static int[] RemoveDuplicates(int[] arr)
            {
                HashSet<int> set = new HashSet<int>(arr);
                return set.ToArray();
            }

            public static List<int> FindIntersection(int[] arr1, int[] arr2)
            {
                Dictionary<int, int> counts = new Dictionary<int, int>();
                foreach (int num in arr1)
                {
                    if (counts.ContainsKey(num))
                    {
                        counts[num]++;
                    }
                    else
                    {
                        counts[num] = 1;
                    }
                }

                List<int> intersection = new List<int>();
                foreach (int num in arr2)
                {
                    if (counts.ContainsKey(num) && counts[num] > 0)
                    {
                        intersection.Add(num);
                        counts[num]--;
                    }
                }
                return intersection;
            }
        }
    }

}
