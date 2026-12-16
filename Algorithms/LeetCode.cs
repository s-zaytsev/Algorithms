namespace Algorithms;

using System.Numerics;
using System.Text;

class LeetCode
{
    public string CustomSortString(string order, string s)
    {
        var sb = new StringBuilder();

        foreach (var c in order)
        {
            foreach (var letter in s)
            {
                if (letter == c) sb.Append(letter);
            }
        }

        var hashset = new HashSet<char>(order.ToCharArray());

        foreach (var letter in s)
        {
            if (!hashset.Contains(letter)) sb.Append(letter);
        }

        return sb.ToString();
    }

    public int[][] FindFarmland(int[][] land)
    {
        var result = new List<int[]>();

        var directions = new (int rowShift, int columnShift)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };

        for (int row = 0; row < land.Length; row++)
        {
            for (int column = 0; column < land[row].Length; column++)
            {
                if (land[row][column] == 1)
                {
                    var coordinates = FindFarmlandDFS(land, row, column, directions);

                    result.Add([row, column, coordinates.row, coordinates.column]);
                }
            }
        }

        return result.ToArray();
    }

    private (int row, int column) FindFarmlandDFS(int[][] land, int row, int column, (int rowShift, int columnShift)[] directions)
    {
        var maxCoordinates = (row, column);
        land[row][column] = 0;

        foreach (var (rowShift, columnShift) in directions)
        {
            var shiftedRow = row + rowShift;
            var shiftedColumn = column + columnShift;

            if (shiftedRow < 0 ||
                shiftedColumn < 0 ||
                shiftedRow >= land.Length ||
                shiftedColumn >= land[row].Length ||
                land[shiftedRow][shiftedColumn] == 0)
                continue;

            var coordinates = FindFarmlandDFS(land, shiftedRow, shiftedColumn, directions);

            if (coordinates.row >= maxCoordinates.row && coordinates.column >= maxCoordinates.column)
                maxCoordinates = coordinates;
        }

        return maxCoordinates;
    }

    public string ReplaceDigits(string s)
    {
        var charArray = s.ToCharArray();

        for (int i = 1; i < s.Length; i += 2)
        {
            charArray[i] = (char)((int)s[i - 1] + (s[i] - '0'));
        }

        return new string(charArray);
    }

    public long MaxProduct1(int[] nums)
    {
        long num1 = 0;
        long num2 = 0;

        foreach (var n in nums)
        {
            var abs = Math.Abs(n);
            if (abs > num1)
            {
                num2 = num1;
                num1 = abs;
            }
            else if (abs > num2)
            {
                num2 = abs;
            }
        }

        return num1 * num2 * 100000;
    }

    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var dict = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            dict[nums[i]] = i;
        }

        foreach (var operation in operations)
        {
            var index = dict[operation[0]];
            dict.Remove(operation[0]);
            dict[operation[1]] = index;
            nums[index] = operation[1];
        }

        return nums;
    }

    public string CompressedString(string word)
    {
        var sb = new StringBuilder();
        var index = 0;

        while (index < word.Length)
        {
            var c = word[index];
            var count = 0;

            while (index < word.Length && word[index] == c && count < 9)
            {
                count++;
                index++;
            }

            sb.Append(count);
            sb.Append(c);
        }

        return sb.ToString();
    }

    public int MinimumAverageDifference(int[] nums)
    {
        if (nums.Length <= 1) return 0;

        long sum = 0;
        foreach (var n in nums)
        {
            sum += n;
        }

        long minDifference = int.MaxValue;
        var index = 0;

        long leftSum = 0;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            leftSum += nums[i];
            long rightSum = sum - leftSum;

            long difference = Math.Abs((leftSum / (i + 1)) - (rightSum / (nums.Length - i - 1)));
            if (difference < minDifference)
            {
                minDifference = difference;
                index = i;
            }
        }

        leftSum += nums[^1];

        if (leftSum / nums.Length < minDifference)
        {
            index = nums.Length - 1;
        }

        return index;


        //if (nums.Length <= 1) return 0;

        //Span<int> prefix = stackalloc int[nums.Length];
        //prefix[0] = nums[0];

        //var currentSum = prefix[0];
        //for (int i = 1; i < nums.Length; i++)
        //{
        //    currentSum += nums[i];
        //    prefix[i] = currentSum / (i + 1);
        //}

        //var minDifference = prefix[^1];
        //var index = nums.Length;

        //currentSum = 0;

        //for (int i = nums.Length - 2; i >= 0; i--)
        //{
        //    currentSum += nums[i];
        //    var difference = Math.Abs(prefix[i] - currentSum / (nums.Length - i));

        //    if (difference <= minDifference)
        //    {
        //        minDifference = difference;
        //        index = i;
        //    }
        //}

        //return index;
    }

    public bool ReportSpam(string[] message, string[] bannedWords)
    {
        var hashset = new HashSet<string>(bannedWords);

        var wordsCount = 0;

        foreach (var word in message)
        {
            if (hashset.Contains(word))
            {
                wordsCount++;

                if (wordsCount == 2) return true;
            }
        }

        return false;
    }

    public string StringHash(string s, int k)
    {
        Span<char> span = stackalloc char[s.Length / k];
        var index = 0;

        for (int i = 0; i < s.Length; i += k)
        {
            var sum = 0;

            for (int j = i; j < i + k && j < s.Length; j++)
            {
                sum += s[j] - 'a';
            }

            span[index++] = (char)(sum % 26 + 'a');
        }

        return span.ToString();
    }

    public string ResultingString(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (stack.TryPeek(out var top) && (Math.Abs(top - c) == 1 || Math.Abs(top - c) == 25))
                stack.Pop();
            else
                stack.Push(c);
        }

        if (stack.Count == 0) return string.Empty;

        var charArray = new char[stack.Count];
        var index = charArray.Length - 1;

        while (stack.Count > 0)
        {
            charArray[index--] = stack.Pop();
        }

        return new string(charArray);
    }

    public ListNode DoubleIt(ListNode head)
    {
        BigInteger sum = 0;
        var pointer = head;

        while (pointer != null)
        {
            sum *= 10;
            sum += pointer.val;
            pointer = pointer.next;
        }

        if (sum == 0) return new ListNode(0);

        sum *= 2;

        ListNode result = null;

        while (sum > 0)
        {
            var node = new ListNode((int)(sum % 10), result);
            result = node;
            sum /= 10;
        }

        return result;
    }

    public string ReverseWords2(string s)
    {
        var charArray = s.ToCharArray();
        var vowelsCount = 0;

        var left = 0;
        var right = 0;

        while (right < charArray.Length && charArray[right] != ' ')
        {
            if (charArray[right] == 'a' ||
                charArray[right] == 'e' ||
                charArray[right] == 'i' ||
                charArray[right] == 'o' ||
                charArray[right] == 'u')
                vowelsCount++;

            right++;
        }

        right++;
        left = right;

        var curentVowelsCount = 0;

        while (right < charArray.Length)
        {
            if (charArray[right] == ' ')
            {
                if (curentVowelsCount != vowelsCount)
                {
                    right++;
                    left = right;
                }
                else
                {
                    var tempRight = right - 1;

                    while (left < tempRight)
                    {
                        (charArray[left], charArray[tempRight]) = (charArray[tempRight], charArray[left]);
                        left++;
                        tempRight--;
                    }

                    right++;
                    left = right;
                }

                curentVowelsCount = 0;
            }
            else if (charArray[right] == 'a' ||
                charArray[right] == 'e' ||
                charArray[right] == 'i' ||
                charArray[right] == 'o' ||
                charArray[right] == 'u')
            {
                curentVowelsCount++;
                right++;
            }
            else
            {
                right++;
            }
        }

        if (curentVowelsCount != vowelsCount)
        {
            right++;
            left = right;
        }
        else
        {
            var tempRight = right - 1;

            while (left < tempRight)
            {
                (charArray[left], charArray[tempRight]) = (charArray[tempRight], charArray[left]);
                left++;
                tempRight--;
            }
        }

        return new string(charArray);
    }


    public int MinimumPrefixLength(int[] nums)
    {
        var index = nums.Length - 1;

        while (index > 0 && nums[index] > nums[index - 1])
            index--;

        return index;
    }

    public int MaxContainers(int n, int w, int maxWeight)
    {
        var totalWeight = n * n * w;
        var count = n * n;

        while (totalWeight > maxWeight)
        {
            totalWeight -= w;
            count--;
        }

        return count;
    }

    public string FindCommonResponse(IList<IList<string>> responses)
    {
        var dict = new Dictionary<string, int>();

        var maxCount = 0;

        var result = string.Empty;

        for (int i = 0; i < responses.Count; i++)
        {
            var set = new HashSet<string>(responses[i].Count);

            foreach (var response in responses[i])
            {
                if (set.Contains(response)) continue;

                set.Add(response);

                if (dict.ContainsKey(response)) dict[response]++;
                else dict.Add(response, 1);

                if (dict[response] > maxCount)
                {
                    maxCount = dict[response];
                    result = response;
                }
            }
        }

        foreach (var pair in dict)
        {
            if (pair.Value == maxCount && pair.Key.CompareTo(result) < 0)
            {
                result = pair.Key;
            }
        }

        return result;
    }

    public int MinSubArrayLen(int target, int[] nums)
    {
        var prefix = new int[nums.Length + 1];

        for (int i = 0; i < nums.Length; i++)
        {
            prefix[i + 1] = prefix[i] + nums[i];
        }

        var right = prefix.Length - 1;

        var minSize = int.MaxValue;

        while (prefix[right] >= target)
        {
            var left = 0;

            while (left < right)
            {
                var sum = prefix[right] - prefix[left];
                if (sum >= target)
                    minSize = Math.Min(minSize, right - left);
                if (sum < target) break;
                left++;
            }

            right--;
        }

        return minSize == int.MaxValue ? 0 : minSize;
    }

    public int MinRange(int a, int b, int c)
    {
        if (a == b && a == c) return 0;

        if (a > b && a > c)
        {
            var sum = b + c;
            if (sum < a) a = sum;
        }
        else if (b > a && b > c)
        {
            var sum = a + c;
            if (sum < b) b = sum;
        }
        else
        {
            var sum = a + b;
            if (sum < c) c = sum;
        }

        return Math.Max(Math.Max(a, b), c) - Math.Min(Math.Min(a, b), c);
    }

    public bool CanAliceWin(int n)
    {
        var isAliceTurn = true;
        var amount = 10;

        while (n >= amount)
        {
            n -= amount--;
            isAliceTurn = !isAliceTurn;
        }

        return !isAliceTurn;
    }

    public int SumOfPrimesInRange(int n)
    {
        var result = 0;
        var temp = n;
        var reverse = 0;

        while (temp > 0)
        {
            reverse *= 10;
            reverse += temp % 10;
            temp /= 10;
        }

        var left = Math.Min(n, reverse);
        var right = Math.Max(n, reverse);

        var notPrimeNumbers = new bool[right + 1];
        notPrimeNumbers[0] = true;
        notPrimeNumbers[1] = true;

        for (int i = 2; i < notPrimeNumbers.Length; i++)
        {
            if (!notPrimeNumbers[i])
            {
                for (int j = i * i; j < notPrimeNumbers.Length; j += i)
                {
                    notPrimeNumbers[j] = true;
                }
            }
        }

        for (int i = left; i < notPrimeNumbers.Length; i++)
        {
            if (!notPrimeNumbers[i]) result += i;
        }

        return result;
    }

    public int CountDigitOccurrences(int[] nums, int digit)
    {
        var result = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            while (nums[i] > 0)
            {
                if (nums[i] % 10 == digit) result++;
                nums[i] /= 10;
            }
        }

        return result;
    }

    public string SortVowels(string s)
    {
        var vowels = new Dictionary<char, int>();

        var min = 1;
        var max = 1;

        foreach (var c in s)
        {
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
            {
                if (vowels.ContainsKey(c))
                {
                    vowels[c]++;
                    min = Math.Min(min, vowels[c]);
                    max = Math.Max(max, vowels[c]);
                }
                else vowels.Add(c, 1);
            }
        }

        if (min == max) return s;

        var charArr = s.ToCharArray();
        var index = 0;

        while (index < charArr.Length)
        {
            char c = default;
            int count = 0;

            foreach (var pair in vowels)
            {
                if (pair.Value > count)
                {
                    c = pair.Key;
                    count = pair.Value;
                }
            }

            if (count == 0) break;

            while (count > 0)
            {
                while (!vowels.ContainsKey(charArr[index]))
                    index++;

                charArr[index] = c;
                index++;
                count--;

                vowels[c]--;
            }
        }

        return new string(charArr);
    }

    public bool CheckString(string s)
    {
        for (int i = 1; i < s.Length; i++)
            if (s[i] == 'a' && s[i - 1] == 'b')
                return false;

        return true;
    }

    public int PasswordStrength(string password)
    {
        var hashSet = new HashSet<char>();

        foreach (var c in password)
        {
            hashSet.Add(c);
        }

        var result = 0;

        foreach (var c in hashSet)
        {
            if (char.IsLetter(c) && char.IsLower(c)) result++;
            else if (char.IsLetter(c) && char.IsUpper(c)) result += 2;
            else if (char.IsDigit(c)) result += 3;
            else result += 5;
        }

        return result;
    }

    public int CountSpecialIntegers1(int[] nums)
    {
        var dict = new Dictionary<int, List<int>>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (dict.ContainsKey(nums[i])) dict[nums[i]].Add(i);
            else dict.Add(nums[i], [i]);
        }

        var result = 0;

        foreach (var pair in dict)
        {
            if (pair.Value.Count < 3) continue;

            var distance = pair.Value[1] - pair.Value[0];

            var isSpecial = true;
            for (int i = 1; i < pair.Value.Count; i++)
            {
                if (pair.Value.ElementAt(i) - pair.Value.ElementAt(i - 1) != distance)
                {
                    isSpecial = false;
                    break;
                }
            }

            if (isSpecial) result++;
        }

        return result;
    }

    public int MinimizeSum(int[] nums)
    {
        var min1 = int.MaxValue;
        var min2 = int.MaxValue;
        var min3 = int.MaxValue;

        var max1 = int.MinValue;
        var max2 = int.MinValue;
        var max3 = int.MinValue;

        foreach (var n in nums)
        {
            if (n < min1)
            {
                min3 = min2;
                min2 = min1;
                min1 = n;
            }
            else if (n < min2)
            {
                min3 = min2;
                min2 = n;
            }
            else if (n < min3)
            {
                min3 = n;
            }

            if (n > max1)
            {
                max3 = max2;
                max2 = max1;
                max1 = n;
            }
            else if (n > max2)
            {
                max3 = max2;
                max2 = n;
            }
            else if (n > max3)
            {
                max3 = n;
            }
        }

        return Math.Min(max1 - min3, Math.Min(max3 - min1, max2 - min2));
    }

    public bool IsPalindrome(int x)
    {
        if (x < 0) return false;

        var list = new List<int>();

        while (x > 0)
        {
            list.Add(x % 10);
            x /= 10;
        }

        for (int i = 0; i < list.Count >> 1; i++)
        {
            if (list.ElementAt(i) != list.ElementAt(list.Count - i - 1))
                return false;
        }

        return true;
    }

    public int PivotInteger1(int n)
    {
        var left = 1;
        var right = n;

        var leftSum = 1;
        var rightSum = n;

        while (left < right)
        {
            if (leftSum < rightSum)
            {
                left++;
                leftSum += left;
            }
            else
            {
                right--;
                rightSum += right;
            }
        }

        if (leftSum == rightSum) return left;
        else return -1;
    }

    public bool CanMakeArithmeticProgression1(int[] arr)
    {
        Array.Sort(arr);

        var distance = arr[1] - arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] - arr[i - 1] != distance) return false;
        }

        return true;
    }

    public int MinChanges(string s)
    {
        var changes = 0;

        for (int i = 0; i < s.Length; i += 2)
        {
            if (s[i] != s[i + 1]) changes++;
        }

        return changes;
    }

    public int[] LastVisitedCell(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        var row = 0;
        var column = 0;

        while (true)
        {
            var direction = grid[row][column];

            var newRow = row;
            var newColumn = column;

            if (direction == 'R') newColumn++;
            else if (direction == 'L') newColumn--;
            else if (direction == 'U') newRow--;
            else if (direction == 'D') newRow++;

            if (newRow < 0 ||
                newColumn < 0 ||
                newRow >= m ||
                newColumn >= n ||
                grid[newRow][newColumn] == 'X')
                return [row, column];

            grid[row][column] = 'X';
            row = newRow;
            column = newColumn;
        }
    }

    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        var arr = new int[nums.Count + 1];

        for (int i = 0; i < nums.Count; i++)
        {
            arr[i + 1] = nums[i] + arr[i];
        }

        var result = int.MaxValue;

        for (int i = l; i <= r; i++)
        {
            var left = 0;
            var right = i;

            while (right < arr.Length)
            {
                var current = arr[right] - arr[left];

                if (current > 0) result = Math.Min(result, current);
                left++;
                right++;
            }
        }

        return result == int.MaxValue ? -1 : result;
    }

    public int DeepestLeavesSum(TreeNode root)
    {
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        var sum = 0;

        while (queue.Count > 0)
        {
            var size = queue.Count;
            var current = 0;

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();
                current += node.val;

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }

            sum = current;
        }

        return sum;
    }

    public int LongestMonotonicSubarray(int[] nums)
    {
        var increment = 1;
        var decrement = 1;

        var result = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            var current = nums[i];
            var previous = nums[i - 1];

            if (current > previous)
            {
                increment++;
                decrement = 1;
            }
            else if (current < previous)
            {
                decrement++;
                increment = 1;
            }
            else
            {
                increment = 1;
                decrement = 1;
            }

            result = Math.Max(result, Math.Max(increment, decrement));
        }

        return result;
    }

    public double MinPrice(int[] prices, int[] discounts)
    {
        var result = 0d;

        Array.Sort(prices);
        Array.Sort(discounts);

        var discountIndex = discounts.Length - 1;
        var priceIndex = prices.Length - 1;

        while (discountIndex >= 0 && priceIndex >= 0)
        {
            var newPrice = (double)prices[priceIndex--] * (100 - discounts[discountIndex--]) / 100;
            result += newPrice;
        }

        while (priceIndex >= 0)
        {
            result += prices[priceIndex--];
        }

        return result;
    }

    public IList<IList<string>> FindMismatchedSegments(string s1, string s2)
    {
        var result = new List<IList<string>>();

        var start = 0;
        var left = 0;
        var right = 0;

        while (right < s1.Length)
        {
            if (s1[left] == s2[right])
            {
                if (start == right)
                {
                    left++;
                    right++;
                    start = left;
                }
                else
                {
                    result.Add([s1[start..right], s2[start..right]]);
                    left++;
                    right++;
                    start = right;
                }
            }
            else
            {
                left++;
                right++;
            }
        }

        if (start != right) result.Add([s1[start..right], s2[start..right]]);

        return result;
    }

    public IList<int> FindDuplicates(int[] nums)
    {
        var arr = new bool[100001];
        var result = new List<int>();

        foreach (var n in nums)
        {
            if (arr[n]) result.Add(n);
            else arr[n] = true;
        }

        return result;
    }

    public int CountServers(int[][] grid)
    {
        var result = 0;

        for (int i = 0; i < grid.Length; i++)
        {
            var hashSet = new HashSet<int>(grid[i].Length);

            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == 1) hashSet.Add(j);
            }

            if (hashSet.Count > 1) result += hashSet.Count;
            else
            {
                foreach (int column in hashSet)
                {
                    var count = 0;
                    for (int r = 0; r < grid.Length; r++)
                    {
                        if (grid[r][column] == 1) count++;
                    }
                    if (count > 1) result++;
                }
            }
        }

        return result;
    }

    public IList<int> LexicalOrder(int n)
    {
        var result = new int[n];
        var index = 0;

        for (int i = 1; i <= 9 && i <= n; i++)
        {
            LexicalOrderDFS(i, n, result, ref index);
        }

        return result;
    }

    private void LexicalOrderDFS(int current, int n, int[] result, ref int index)
    {
        if (current > n) return;

        result[index++] = current;

        for (int i = 0; i <= 9 && i <= n; i++)
        {
            LexicalOrderDFS(current * 10 + i, n, result, ref index);
        }
    }

    public TreeNode AddOneRow(TreeNode root, int val, int depth)
    {
        if (depth == 1) return new TreeNode(val, root);

        AddOneRowDFS(root, val, depth, 1);
        return root;
    }

    private void AddOneRowDFS(TreeNode root, int val, int depth, int currentDepth)
    {
        if (root == null) return;

        if (currentDepth == depth - 1)
        {
            var nextLeft = root.left;
            var nextRight = root.right;

            root.left = new(val, nextLeft);
            root.right = new(val, null, nextRight);
            return;
        }

        AddOneRowDFS(root.left, val, depth, currentDepth + 1);
        AddOneRowDFS(root.right, val, depth, currentDepth + 1);
    }

    public int FindTheDistanceValue(int[] arr1, int[] arr2, int d)
    {
        var count = 0;

        foreach (var num1 in arr1)
        {
            var isCorrect = true;

            foreach (var num2 in arr2)
            {
                var distance = Math.Abs(num1 - num2);

                if (distance <= d)
                {
                    isCorrect = false;
                    break;
                }
            }

            if (isCorrect) count++;
        }

        return count;
    }

    public int MinMergedInteger(int[] nums)
    {
        var min = int.MaxValue;

        for (int i = 0; i < nums.Length; i += 2)
        {
            var current1 = nums[i + 1];
            var current2 = nums[i];

            var num = 0;
            var ratio = 1;

            while (current1 > 0)
            {
                num += current1 % 10 * ratio;
                current1 /= 10;
                ratio *= 10;
            }

            while (current2 > 0)
            {
                num += current2 % 10 * ratio;
                current2 /= 10;
                ratio *= 10;
            }

            min = Math.Min(min, num);
        }

        return min;
    }

    public int MinMoves(int[] nums)
    {
        var max = 0;

        foreach (var n in nums)
            if (n > max) max = n;

        var result = 0;

        foreach (var n in nums)
            result += max - n;

        return result;
    }

    public int MinMoves2(int[] nums)
    {
        Array.Sort(nums);

        var standard = nums[nums.Length >> 1];

        var result = 0;

        foreach (var n in nums)
        {
            result += Math.Abs(standard - n);
        }

        return result;
    }

    public TreeNode ReverseOddLevels(TreeNode root)
    {
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        var level = 0;
        while (queue.Count > 0)
        {
            var size = queue.Count;

            if (level % 2 != 0)
            {
                var arr = new TreeNode[size];

                for (int i = 0; i < size; i++)
                {
                    var node = queue.Dequeue();

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);

                    arr[i] = node;
                }

                for (int i = 0; i < size >> 1; i++)
                {
                    (arr[i].val, arr[size - i - 1].val) = (arr[size - i - 1].val, arr[i].val);
                }
            }
            else
            {
                for (int i = 0; i < size; i++)
                {
                    var node = queue.Dequeue();

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);
                }
            }

            level++;
        }

        return root;
    }

    public int VowelConsonantScore(string s)
    {
        var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };

        var v = 0;
        var c = 0;

        foreach (var letter in s)
        {
            if (vowels.Contains(letter)) v++;
            else if (char.IsLetter(letter)) c++;
        }

        if (c == 0) return 0;

        return v / c;
    }

    public int MaximumPossibleSize(int[] nums)
    {
        var stack = new Stack<int>();

        for (int i = nums.Length - 1; i >= 0; i--)
        {
            var n = nums[i];
            while (stack.TryPeek(out var top) && top < n)
                stack.Pop();
            stack.Push(n);
        }

        return stack.Count;
    }

    public int MinLengthAfterRemovals(string s)
    {
        var stack = new Stack<int>();

        foreach (char c in s)
        {
            if (stack.TryPeek(out var top) && top != c)
                stack.Pop();
            else stack.Push(c);
        }

        return stack.Count;
    }

    public int DominantIndices(int[] nums)
    {
        var sum = 0;
        var result = 0;

        Span<double> arr = stackalloc double[nums.Length + 1];

        for (int i = nums.Length - 1; i >= 1; i--)
        {
            arr[i] = (double)(nums[i] + sum) / (nums.Length - i);
            sum += nums[i];

            if (nums[i - 1] > arr[i]) result++;
        }

        return result;
    }

    public string[] CreateGrid(int m, int n)
    {
        var result = new string[m];

        Span<char> span = stackalloc char[n];

        for (int i = 0; i < n; i++)
        {
            span[i] = '.';
        }

        result[0] = span.ToString();

        for (int i = 1; i < m; i++)
        {
            for (int j = 0; j < n - 1; j++)
            {
                span[j] = '#';
            }

            span[n - 1] = '.';
            result[i] = span.ToString();
        }

        return result;
    }

    public int CountIslands(int[][] grid, int k)
    {
        var result = 0;

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == 0) continue;

                var sum = 0L;
                CountIslandsDFS(grid, i, j, ref sum);

                if (sum % k == 0)
                    result++;
            }
        }

        return result;
    }

    private void CountIslandsDFS(int[][] grid, int row, int column, ref long sum)
    {
        if (row < 0 ||
            row >= grid.Length ||
            column < 0 ||
            column >= grid[row].Length ||
            grid[row][column] == 0)
            return;

        sum += grid[row][column];
        grid[row][column] = 0;

        CountIslandsDFS(grid, row + 1, column, ref sum);
        CountIslandsDFS(grid, row - 1, column, ref sum);
        CountIslandsDFS(grid, row, column + 1, ref sum);
        CountIslandsDFS(grid, row, column - 1, ref sum);
    }

    public int CalculateScore(int a, int b)
    {
        var scoreA = 0;

        while (a != 0)
        {
            a = a & (a - 1);
            scoreA++;
        }

        var scoreB = 0;

        while (b != 0)
        {
            b = b & (b - 1);
            scoreB++;
        }

        return scoreA >= scoreB ? scoreA * scoreB : scoreB / scoreA;
    }

    public int CountDaysTogether(string arriveAlice, string leaveAlice, string arriveBob, string leaveBob)
    {
        int GetDayOfYear(string str)
        {
            var day = (str[3] - '0') * 10 + str[4] - '0';
            var month = (str[0] - '0') * 10 + str[1] - '0';
            var date = new DateTime(2026, month, day);

            return date.DayOfYear;
        }

        var result = 0;

        var aliceStart = GetDayOfYear(arriveAlice);
        var aliceEnd = GetDayOfYear(leaveAlice);

        var bobStart = GetDayOfYear(arriveBob);
        var bobEnd = GetDayOfYear(leaveBob);

        for (int i = 1; i <= 365; i++)
        {
            if (i >= aliceStart && i <= aliceEnd && i >= bobStart && i <= bobEnd)
                result++;
        }

        return result;
    }

    public int ThirdMax(int[] nums)
    {
        int? first = null;
        int? second = null;
        int? third = null;

        foreach (var n in nums)
        {
            if (!first.HasValue || n >= first.Value)
            {
                if (first.HasValue && first.Value == n) continue;
                third = second;
                second = first;
                first = n;
            }
            else if (!second.HasValue || n >= second.Value)
            {
                if (second.HasValue && second.Value == n) continue;
                third = second;
                second = n;
            }
            else if (!third.HasValue || n >= third.Value)
            {
                if (third.HasValue && third.Value == n) continue;
                third = n;
            }
        }

        return third ?? first.Value;
    }

    public bool CheckPrimeFrequency(int[] nums)
    {
        bool IsSimple(int n)
        {
            for (int i = 2; i <= n >> 1; i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        var arr = new int[101];

        foreach (var n in nums) arr[n]++;

        foreach (var n in arr)
            if (n > 1 && IsSimple(n))
                return true;

        return false;
    }

    public int CountSpecialIntegers(int[] nums)
    {
        var result = 0;
        var dict = new Dictionary<int, List<int>>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (dict.TryGetValue(nums[i], out var value)) value.Add(i);
            else dict.Add(nums[i], [i]);
        }

        foreach (var pair in dict)
        {
            if (pair.Value.Count != 3) continue;
            if (pair.Value[1] - pair.Value[0] == pair.Value[2] - pair.Value[1])
                result++;
        }

        return result;
    }

    public bool ContainsNearbyDuplicate(int[] nums, int k)
    {
        var dict = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (!dict.TryGetValue(nums[i], out int value))
                dict.Add(nums[i], i);

            else if (Math.Abs(i - value) <= k)
                return true;

            else dict[nums[i]] = i;
        }

        return false;
    }

    public IList<int> TargetIndices(int[] nums, int target)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] == target)
            {
                left = mid;
                right = mid;

                while (left > 0 && nums[left - 1] == target)
                    left--;

                while (right < nums.Length - 1 && nums[right + 1] == target)
                    right++;

                var result = new List<int>(right - left + 1);

                for (int i = left; i <= right; i++)
                {
                    result.Add(i);
                }

                return result;
            }

            if (nums[mid] > target) right = mid - 1;
            else left = mid + 1;
        }

        return [];
    }

    public int MinOperations(string[] logs)
    {
        var result = 0;

        foreach (var log in logs)
        {
            if (log == "../")
            {
                if (result > 0) result--;
            }
            else if (log == "./") continue;
            else result++;
        }

        return result;
    }

    public int FinalPositionOfSnake(int n, IList<string> commands)
    {
        var result = 0;

        foreach (var command in commands)
        {
            if (command == "UP") result -= n;
            else if (command == "DOWN") result += n;
            else if (command == "RIGHT") result += 1;
            else result -= 1;
        }

        return result;
    }

    public IList<IList<int>> KSmallestPairs(int[] nums1, int[] nums2, int k)
    {
        var result = new List<IList<int>>(k);

        var queue = new PriorityQueue<(int, int), int>(
            k + 1, Comparer<int>.Create((x, y) => y - x));

        var maxPriority = int.MaxValue;

        foreach (var num1 in nums1)
        {
            foreach (var num2 in nums2)
            {
                var sum = num1 + num2;
                if (sum >= maxPriority) break;

                queue.Enqueue((num1, num2), sum);

                if (queue.Count > k)
                    queue.TryDequeue(out _, out maxPriority);
            }
        }

        while (queue.Count > 0)
        {
            var (num1, num2) = queue.Dequeue();
            result.Add([num1, num2]);
        }

        return result;
    }

    public int SumCounts(IList<int> nums)
    {
        var result = 0;
        var hashset = new HashSet<int>();

        for (int i = 0; i < nums.Count; i++)
        {
            for (int j = i; j < nums.Count; j++)
            {
                hashset.Add(nums[j]);
                result += hashset.Count * hashset.Count;
            }

            hashset.Clear();
        }

        return result;
    }

    public int MaximizeExpressionOfThree(int[] nums)
    {
        var max = int.MinValue;
        var prevMax = int.MinValue;
        var min = int.MaxValue;

        foreach (var n in nums)
        {
            if (n > max)
            {
                prevMax = max;
                max = n;
            }
            else if (n > prevMax)
            {
                prevMax = n;
            }

            if (n < min) min = n;
        }

        return max + prevMax - min;
    }

    public bool ThreeFibonacciSum(int n)
    {
        var num1 = 0;
        var num2 = 1;
        var num3 = 1;

        var sum = num1 + num2 + num3;

        while (sum <= n)
        {
            if (sum == n) return true;

            num1 = num2;
            num2 = num3;
            num3 = num1 + num2;

            sum = num1 + num2 + num3;
        }

        return false;
    }

    public char NextGreatestLetter(char[] letters, char target)
    {
        var left = 0;
        var right = letters.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (letters[mid] == target) return letters[mid + 1];
            else if (letters[mid] < target) left = mid + 1;
            else right = mid - 1;
        }

        return letters[0];
    }

    public int MySqrt(int x)
    {
        if (x < 2) return x;

        long left = 0;
        long right = x >> 1;

        while (left <= right)
        {
            long mid = left + (right - left) / 2;
            long midNext = mid + 1;

            long product = mid * mid;
            long nextProduct = midNext * midNext;

            if (product == x) return (int)mid;
            else if (product < x && nextProduct > x) return (int)mid;
            else if (product < x) left = mid + 1;
            else right = mid - 1;
        }

        return -1;
    }

    public int SumOfSquares(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (int i = 0; i < n; i++)
        {
            if (n % (i + 1) == 0)
                result += nums[i] * nums[i];
        }

        return result;
    }

    public bool IsPerfectSquare(int num)
    {
        if (num <= 2) return true;

        long left = 1;
        long right = num >> 1;

        while (left <= right)
        {
            long mid = left + (right - left) / 2;

            long product = mid * mid;

            if (product == num) return true;
            else if (product < num) left = mid + 1;
            else right = mid - 1;
        }

        return false;
    }

    public int EarliestTime(int[][] tasks)
    {
        var result = int.MaxValue;

        foreach (var pair in tasks)
            result = Math.Min(result, pair[0] + pair[1]);

        return result;
    }

    public string RemoveOuterParentheses(string s)
    {
        var list = new List<string>();

        var left = 0;
        var right = 0;

        var stack = new Stack<char>();

        while (right < s.Length)
        {
            if (stack.Count == 0 && right != left)
            {
                list.Add(s.Substring(left, right - left));
                left = right;
            }

            if (s[right] == ')' && stack.TryPeek(out var top) && top == '(')
                stack.Pop();
            else stack.Push(s[right]);

            right++;
        }

        list.Add(s.Substring(left, right - left));

        var result = string.Empty;

        foreach (var item in list)
        {
            if (item.Length > 2)
            {
                result += item.Substring(1, item.Length - 2);
            }
        }

        return result;
    }

    public int MinimumIndex(int[] capacity, int itemSize)
    {
        var minCapacity = int.MaxValue;
        var index = -1;

        for (int i = 0; i < capacity.Length; i++)
        {
            var current = capacity[i];
            if (current == itemSize) return i;
            if (current > itemSize && current < minCapacity)
            {
                minCapacity = current;
                index = i;
            }
        }

        return index;
    }

    public int MinAddToMakeValid(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (c == ')' && stack.TryPeek(out var top) && top == '(')
                stack.Pop();
            else stack.Push(c);
        }

        return stack.Count;
    }

    public string GenerateTag(string caption)
    {
        var sb = new StringBuilder(101);
        sb.Append("#");

        var shouldBeUpper = false;
        var index = 0;

        while (index < caption.Length && caption[index] == ' ')
            index++;

        while (sb.Length < 100 && index < caption.Length)
        {
            if (caption[index] == ' ') shouldBeUpper = true;
            else if (shouldBeUpper)
            {
                sb.Append(char.ToUpper(caption[index]));
                shouldBeUpper = false;
            }
            else sb.Append(char.ToLower(caption[index]));

            index++;
        }

        return sb.ToString();
    }

    public int AbsDifference(int[] nums, int k)
    {
        var arr = new int[101];

        foreach (var n in nums)
            arr[n]++;

        var min = 0;
        var max = 0;

        var minK = k;
        var maxK = k;

        for (int i = 0; i < arr.Length && minK > 0; i++)
        {
            if (arr[i] > 0)
            {
                for (int j = 0; j < arr[i] && minK > 0; j++)
                {
                    min += i;
                    minK--;
                }
            }
        }

        for (int i = arr.Length - 1; i >= 0 && maxK > 0; i--)
        {
            if (arr[i] > 0)
            {
                for (int j = 0; j < arr[i] && maxK > 0; j++)
                {
                    max += i;
                    maxK--;
                }
            }
        }

        return Math.Abs(max - min);
    }

    public int FirstMatchingIndex(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        while (left <= right)
        {
            if (s[left++] == s[right--])
                return left - 1;
        }

        return -1;
    }

    public int MinimumSwaps(int[] nums)
    {
        var result = 0;

        var left = 0;
        var right = nums.Length - 1;

        while (left < right)
        {
            while (nums[right] == 0 && left < right)
            {
                right--;
            }

            while (nums[left] != 0 && left < right)
            {
                left++;
            }

            if (left < right)
            {
                (nums[left], nums[right]) = (nums[right], nums[left]);
                result++;
                left++;
                right--;
            }
        }

        return result;
    }

    public IList<string> GenerateParenthesis(int n)
    {
        var result = new List<string>();
        GenerateParenthesisDFS(n, 0, 0, stackalloc char[n * 2], 0, result);
        return result;
    }

    private void GenerateParenthesisDFS(int n, int open, int close, Span<char> span, int index, List<string> result)
    {
        if (open == n && close == n)
        {
            result.Add(span.ToString());
            return;
        }

        if (open < n)
        {
            span[index] = '(';
            GenerateParenthesisDFS(n, open + 1, close, span, index + 1, result);
        }

        if (close < open)
        {
            span[index] = ')';
            GenerateParenthesisDFS(n, open, close + 1, span, index + 1, result);
        }
    }

    public int CountBattleships(char[][] board)
    {
        var result = 0;

        for (int i = 0; i < board.Length; i++)
        {
            for (int j = 0; j < board[i].Length; j++)
            {
                if (board[i][j] == 'X')
                {
                    CountBattleshipsDFS(board, i, j);
                    result++;
                }

            }
        }

        return result;
    }

    private void CountBattleshipsDFS(char[][] board, int row, int column)
    {
        if (row < 0 ||
            column < 0 ||
            row >= board.Length ||
            column >= board[row].Length ||
            board[row][column] == '.')
            return;

        board[row][column] = '.';

        CountBattleshipsDFS(board, row + 1, column);
        CountBattleshipsDFS(board, row - 1, column);
        CountBattleshipsDFS(board, row, column + 1);
        CountBattleshipsDFS(board, row, column - 1);
    }

    public bool IsMiddleElementUnique(int[] nums)
    {
        var arr = new int[101];

        foreach (var n in nums)
            arr[n]++;

        return arr[nums[nums.Length >> 1]] == 1;
    }

    public int FirstUniqueEven(int[] nums)
    {
        var dict = new Dictionary<int, int>();

        foreach (var n in nums)
        {
            if (!dict.ContainsKey(n)) dict.Add(n, 1);
            else dict[n]++;
        }

        foreach (var pair in dict)
        {
            if (pair.Key % 2 == 0 && pair.Value == 1)
                return pair.Key;
        }

        return -1;
    }

    public bool HasValidPath(char[][] grid)
    {
        Span<int> dpTop = stackalloc int[grid[0].Length];
        dpTop[0] = grid[0][0] == '(' ? 1 : -1;

        for (int i = 1; i < dpTop.Length; i++)
        {
            var num = grid[0][i] == '(' ? 1 : -1;
            dpTop[i] = dpTop[i - 1] + num;
        }

        Span<int> dpBottom = stackalloc int[grid[0].Length];

        for (int i = 1; i < grid.Length; i++)
        {
            var num = grid[i][0] == '(' ? 1 : -1;
            dpBottom[0] = num + dpTop[0];

            for (int j = 1; j < grid[i].Length; j++)
            {
                num = grid[i][j] == '(' ? 1 : -1;
                var top = dpTop[j] + num;
                var left = dpBottom[j - 1] + num;

                var closest = Math.Abs(0 - top) < Math.Abs(0 - left) ? top : left;
                dpBottom[j] = closest;
            }

            dpTop = dpBottom;
        }

        return dpTop[^1] == 0;
    }

    public int MaxDepth(string s)
    {
        var max = 0;
        var current = 0;

        foreach (var c in s)
        {
            if (c == '(')
                max = Math.Max(++current, max);
            else if (c == ')')
                current--;
        }

        return max;
    }

    public string ReverseParentheses(string s)
    {
        var stack = new Stack<char>();
        var queue = new Queue<char>();

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == ')')
            {
                while (stack.TryPop(out var top) && top != '(')
                    queue.Enqueue(top);

                while (queue.Count > 0)
                    stack.Push(queue.Dequeue());
            }
            else
                stack.Push(s[i]);
        }

        return new string(stack.Reverse().ToArray());
    }

    public string Evaluate(string s, IList<IList<string>> knowledge)
    {
        var words = new Dictionary<string, string>(knowledge.Count);

        foreach (var pair in knowledge)
        {
            words.Add(pair[0], pair[1]);
        }

        var sb = new StringBuilder();

        var index = 0;

        while (index < s.Length)
        {
            if (s[index] != '(')
            {
                sb.Append(s[index]);
            }
            else
            {
                index++;

                var left = index;
                var right = index;

                while (s[right] != ')')
                {
                    right++;
                }

                var word = s.Substring(left, right - left);
                if (words.TryGetValue(word, out var value)) sb.Append(value);
                else sb.Append('?');

                index = right;
            }

            index++;
        }

        return sb.ToString();
    }

    public string LargestEven(string s)
    {
        var lastIndex = s.Length - 1;

        while (lastIndex >= 0 && s[lastIndex] != '2')
            lastIndex--;

        if (lastIndex < 0) return string.Empty;
        return s.Substring(0, lastIndex);
    }

    public int SmallestIndex(int[] nums)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            var n = nums[i];
            var sum = 0;

            while (n > 0)
            {
                var reminder = n % 10;
                sum += reminder;
                n /= 10;
            }

            if (sum == i) return i;
        }

        return -1;
    }

    public bool CheckPerfectNumber(int num)
    {
        var sum = 0;

        for (int i = 1; i < num && sum < num; i++)
        {
            if (num % i == 0) sum += i;
        }

        return sum == num;
    }

    public int[] SingleNumberIII(int[] nums)
    {
        var hashSet = new HashSet<int>(nums.Length);

        foreach (var n in nums)
        {
            if (hashSet.Contains(n)) hashSet.Remove(n);
            else hashSet.Add(n);
        }

        return hashSet.ToArray();
    }

    public string MakeGood(string s)
    {
        var stack = new Stack<char>();

        for (int i = 0; i < s.Length; i++)
        {
            if (stack.TryPeek(out var top) && char.ToLower(top) == char.ToLower(s[i]) && top != s[i])
                stack.Pop();
            else stack.Push(s[i]);
        }

        return new string([.. stack.Reverse()]);
    }

    public string FrequencySort(string s)
    {
        var dict = new Dictionary<char, int>();

        foreach (var c in s)
        {
            if (dict.ContainsKey(c)) dict[c]++;
            else dict.Add(c, 1);
        }

        var sb = new StringBuilder();

        foreach (var pair in dict.OrderByDescending(x => x.Value))
        {
            for (int i = 0; i < pair.Value; i++)
            {
                sb.Append(pair.Key);
            }
        }

        return sb.ToString();
    }

    public bool CheckOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2)
    {
        int nearestX = Math.Clamp(xCenter, x1, x2);
        int nearestY = Math.Clamp(yCenter, y1, y2);

        int deltaX = nearestX - xCenter;
        int deltaY = nearestY - yCenter;

        return Math.Sqrt(deltaX * deltaX + deltaY * deltaY) <= radius;
    }

    public string GenerateTheString(int n)
    {
        Span<char> span = stackalloc char[n];

        for (int i = 0; i < n; i++)
            span[i] = 'a';

        if (n % 2 == 0) span[^1] = 'b';
        return span.ToString();
    }

    public IList<int> GetAllElements(TreeNode root1, TreeNode root2)
    {
        var result = new List<int>();
        GetAllElementsDFS(root1, result);
        GetAllElementsDFS(root2, result);

        result.Sort();
        return result;
    }

    private void GetAllElementsDFS(TreeNode node, List<int> nums)
    {
        if (node == null) return;

        nums.Add(node.val);
        GetAllElementsDFS(node.left, nums);
        GetAllElementsDFS(node.right, nums);
    }

    public TreeNode SortedListToBST(ListNode head)
    {
        if (head == null)
            return null;

        if (head.next == null)
            return new(head.val);

        ListNode slow = head;
        ListNode fast = head.next;
        ListNode prev = null;

        while (fast != null)
        {
            prev = slow;
            slow = slow.next;
            fast = fast.next?.next;
        }

        ListNode right = slow.next;
        prev?.next = null;
        ListNode left = head;

        var tree = new TreeNode(slow.val, SortedListToBST(left), SortedListToBST(right));
        return tree;
    }

    public int[] ShortestToChar(string s, char c)
    {
        var result = new int[s.Length];

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] != c) continue;

            var left = i - 1;
            var leftDistance = 1;

            var right = i + 1;
            var rightDistance = 1;

            while (left >= 0 && s[left] != c && (result[left] == 0 || result[left] > leftDistance))
                result[left--] = leftDistance++;

            while (right < s.Length && s[right] != c && (result[right] == 0 || result[right] > rightDistance))
                result[right++] = rightDistance++;
        }

        return result;
    }

    public ListNode RemoveNodes(ListNode head)
    {
        var stack = new Stack<ListNode>();
        var pointer = head;

        while (pointer != null)
        {
            while (stack.Count > 0 && stack.Peek().val < pointer.val)
            {
                stack.Pop();
            }

            stack.Push(pointer);
            pointer = pointer.next;
        }

        ListNode result = null;

        while (stack.Count > 0)
        {
            var node = stack.Pop();
            node.next = result;
            result = node;
        }

        return result;
    }

    public bool IsRectangleOverlap(int[] rec1, int[] rec2)
    {
        return rec2[0] < rec1[2] &&
            rec2[1] < rec1[3] &&
            rec2[2] > rec1[0] &&
            rec2[3] > rec1[1];
    }

    public int MinAbsoluteDifference(int[] nums)
    {
        var stack = new Stack<int>();
        var result = nums.Length;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 0) continue;

            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[j] == 0 || nums[j] == nums[i]) continue;

                result = Math.Min(Math.Abs(i - j), result);
            }
        }

        return result == nums.Length ? -1 : result;
    }

    public bool IsPalindromeStrict(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        while (left < right)
        {
            if (!char.IsLetter(s[left]) && !char.IsDigit(s[left])) left++;
            else if (!char.IsLetter(s[right]) && !char.IsDigit(s[right])) right--;
            else if (char.ToLower(s[left]) != char.ToLower(s[right])) return false;
            else
            {
                left++;
                right--;
            }
        }

        return true;
    }

    public int[] SortedSquares(int[] nums)
    {
        for (int i = 0; i < nums.Length; i++)
            nums[i] = nums[i] * nums[i];

        Array.Sort(nums);
        return nums;
    }

    public int TotalNumbers(int[] digits)
    {
        var hashset = new HashSet<int>();

        for (int i = 0; i < digits.Length; i++)
        {
            for (int j = i + 1; j < digits.Length; j++)
            {
                for (int k = j + 1; k < digits.Length; k++)
                {
                    var one = digits[i] * 100 + digits[j] * 10 + digits[k];
                    var two = digits[i] * 100 + digits[k] * 10 + digits[j];
                    var three = digits[j] * 100 + digits[i] * 10 + digits[k];
                    var four = digits[j] * 100 + digits[k] * 10 + digits[i];
                    var five = digits[k] * 100 + digits[i] * 10 + digits[j];
                    var six = digits[k] * 100 + digits[j] * 10 + digits[i];

                    if (one >= 100 && one % 2 == 0) hashset.Add(one);
                    if (two >= 100 && two % 2 == 0) hashset.Add(two);
                    if (three >= 100 && three % 2 == 0) hashset.Add(three);
                    if (four >= 100 && four % 2 == 0) hashset.Add(four);
                    if (five >= 100 && five % 2 == 0) hashset.Add(five);
                    if (six >= 100 && six % 2 == 0) hashset.Add(six);
                }
            }
        }

        return hashset.Count;
    }

    public int AverageOfSubtree(TreeNode root)
    {
        if (root == null) return 0;
        var result = 0;
        AverageOfSubtreeDFS(root, ref result);
        return result;
    }

    private (int sum, int count) AverageOfSubtreeDFS(TreeNode node, ref int result)
    {
        if (node == null) return (0, 0);

        var left = AverageOfSubtreeDFS(node.left, ref result);
        var right = AverageOfSubtreeDFS(node.right, ref result);
        var sum = left.sum + right.sum + node.val;
        var count = left.count + right.count + 1;

        var average = sum / count;
        if (average == node.val)
            result++;

        return (sum, count);
    }

    public long CountCommas(long n)
    {
        long result = 0;
        long number = 1000;

        while (number <= n)
        {
            result += n - number + 1;
            number *= 1000;
        }

        return result;
    }

    public int[] FindDegrees(int[][] matrix)
    {
        var result = new int[matrix.Length];

        for (int i = 0; i < matrix.Length; i++)
            for (int j = 0; j < matrix[i].Length; j++)
                if (matrix[i][j] == 1) result[i]++;

        return result;
    }

    public int CountCommas(int n)
    {
        if (n < 1000) return 0;
        var result = 0;
        var ratio = 1;

        while (n > 0)
        {
            var reminder = n % 1000 * ratio;
            result += reminder;
            ratio *= 1000;
            n = (n / 1000) - 1;
        }

        return result + 1;
    }

    public int DistinctSubseqII(string s)
    {
        var length = s.Length;
        var mod = 1_000_000_007;

        var dp = new int[length + 1];
        dp[0] = 1;

        var last = new int[26];
        Array.Fill(last, -1);

        for (int i = 0; i < length; i++)
        {
            var lastIndex = s[i] - 'a';
            var dpIndex = i + 1;
            dp[dpIndex] = dp[i] * 2 % mod;

            if (last[lastIndex] >= 0)
            {
                dp[dpIndex] -= dp[last[lastIndex]];
                dp[dpIndex] %= mod;
            }

            last[lastIndex] = i;
        }

        dp[^1]--;
        if (dp[length] < 0) dp[length] += mod;
        return dp[^1];
    }

    public int[] ConcatWithReverse(int[] nums)
    {
        var result = new int[nums.Length + nums.Length];

        for (int i = 0; i < nums.Length; i++)
        {
            result[i] = nums[i];
            result[result.Length - i - 1] = nums[i];
        }

        return result;
    }

    public string TrafficSignal(int timer)
    {
        if (timer > 30 && timer <= 90) return "Red";
        else if (timer == 30) return "Orange";
        else if (timer == 0) return "Green";
        else return "Invalid";
    }

    public int FirstStableIndex2(int[] nums, int k)
    {
        Span<int> span1 = stackalloc int[nums.Length];
        Span<int> span2 = stackalloc int[nums.Length];

        span1[0] = nums[0];
        span2[^1] = nums[^1];

        for (int i = 1; i < nums.Length; i++)
        {
            span1[i] = Math.Max(span1[i - 1], nums[i]);
        }

        for (int i = nums.Length - 2; i >= 0; i--)
        {
            span2[i] = Math.Min(span2[i + 1], nums[i]);
        }

        for (int i = 0; i < nums.Length; i++)
        {
            var num = span1[i] - span2[i];
            if (num <= k) return i;
        }

        return -1;
    }

    public int FirstStableIndex(int[] nums, int k)
    {
        Span<int> span1 = stackalloc int[nums.Length];
        Span<int> span2 = stackalloc int[nums.Length];

        span1[0] = nums[0];
        span2[^1] = nums[^1];

        for (int i = 1; i < nums.Length; i++)
        {
            span1[i] = Math.Max(span1[i - 1], nums[i]);
        }

        for (int i = nums.Length - 2; i >= 0; i--)
        {
            span2[i] = Math.Min(span2[i + 1], nums[i]);
        }

        for (int i = 0; i < nums.Length; i++)
        {
            var num = span1[i] - span2[i];
            if (num <= k) return i;
        }

        return -1;
    }

    public bool UniformArray(int[] nums1)
    {
        var min = nums1[0];
        var hasOdd = false;

        foreach (var n in nums1)
        {
            min = Math.Min(min, n);
            if (!hasOdd && n % 2 != 0) hasOdd = true;
        }

        if (min % 2 != 0) return true;

        return !hasOdd;
    }

    public int[] SuccessfulPairs(int[] spells, int[] potions, long success)
    {
        var result = new int[spells.Length];

        Array.Sort(potions);

        for (int i = 0; i < spells.Length; i++)
        {
            if ((long)potions[0] * spells[i] >= success) result[i] = potions.Length;
            else if ((long)potions[^1] * spells[i] < success) continue;
            else
            {
                var left = 0;
                var right = potions.Length - 1;

                while (left <= right)
                {
                    var mid = left + (right - left) / 2;

                    if ((long)potions[mid] * spells[i] >= success)
                    {
                        right = mid - 1;
                    }
                    else
                    {
                        left = mid + 1;
                    }
                }

                result[i] = potions.Length - left;
            }
        }

        return result;
    }

    public int MinMoves(string[] classroom, int energy)
    {
        var rows = classroom.Length;
        var columns = classroom[0].Length;

        var garbageCount = 0;
        var startRow = 0;
        var startColumn = 0;

        var garbagePositions = new List<(int row, int col)>();

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < classroom[row].Length; column++)
            {
                if (classroom[row][column] == 'S')
                {
                    startRow = row;
                    startColumn = column;
                }
                else if (classroom[row][column] == 'L')
                {
                    garbageCount++;
                    garbagePositions.Add((row, column));
                }
            }
        }

        if (garbageCount == 0) return 0;

        var queue = new Queue<(int row, int column, int garbage, int energyCount, int steps)>();
        var visited = new bool[rows, columns, 1 << garbageCount, energy + 1];

        queue.Enqueue((startRow, startColumn, 0, energy, 0));
        visited[startRow, startColumn, 0, energy] = true;
        var directions = new (int rowShift, int columnShift)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };

        while (queue.Count > 0)
        {
            var size = queue.Count;

            for (int i = 0; i < size; i++)
            {
                var (row, column, garbage, energyCount, steps) = queue.Dequeue();

                foreach (var (rowShift, columnShift) in directions)
                {
                    var shiftedRow = row + rowShift;
                    var shiftedColumn = column + columnShift;

                    if (shiftedRow < 0 ||
                        shiftedColumn < 0 ||
                        shiftedRow > rows - 1 ||
                        shiftedColumn > columns - 1 ||
                        energyCount == 0 ||
                        classroom[shiftedRow][shiftedColumn] == 'X')
                        continue;

                    var garbageMask = garbage;
                    var ec = energyCount - 1;
                    var sc = steps + 1;

                    if (classroom[shiftedRow][shiftedColumn] == 'L')
                    {
                        var garbageIndex = garbagePositions.IndexOf((shiftedRow, shiftedColumn));

                        garbageMask = garbage | (1 << garbageIndex);

                        if (garbageMask == (1 << garbageCount) - 1)
                            return sc;
                    }
                    else if (classroom[shiftedRow][shiftedColumn] == 'R')
                    {
                        ec = energy;
                    }

                    if (!visited[shiftedRow, shiftedColumn, garbageMask, ec])
                    {
                        queue.Enqueue((shiftedRow, shiftedColumn, garbageMask, ec, sc));
                        visited[shiftedRow, shiftedColumn, garbageMask, ec] = true;
                    }
                }
            }
        }

        return -1;
    }

    public bool IsAdjacentDiffAtMostTwo(string s)
    {
        for (int i = 1; i < s.Length; i++)
        {
            if (Math.Abs(s[i] - s[i - 1]) > 2)
                return false;
        }

        return true;
    }

    public int[] NodesBetweenCriticalPoints(ListNode head)
    {
        var pointer = head;

        while (pointer.next != null)
        {
            if ((pointer.next?.val > pointer.val && pointer.next?.val > pointer.next?.next?.val) ||
                (pointer.next?.val < pointer.val && pointer.next?.val < pointer.next?.next?.val))
                break;

            pointer = pointer.next;
        }

        if (pointer == null) return [-1, -1];

        var max = 0;
        var min = int.MaxValue;

        var currentMin = 0;
        var step = 0;

        while (pointer.next != null)
        {
            if ((pointer.next?.val > pointer.val && pointer.next?.val > pointer.next?.next?.val) ||
                (pointer.next?.val < pointer.val && pointer.next?.val < pointer.next?.next?.val))
            {
                max = step;
                if (currentMin > 0)
                {
                    min = Math.Min(currentMin, min);
                    currentMin = 0;
                }
            }

            pointer = pointer.next;
            step++;
            currentMin++;
        }

        if (max == 0 || min == int.MaxValue) return [-1, -1];

        return [min, max];
    }

    public int MinimumDeletions(int[] nums)
    {
        var min = nums[0];
        var minIndex = 0;
        var max = nums[0];
        var maxIndex = 0;

        for (int i = 1; i < nums.Length; i++)
        {
            var num = nums[i];

            if (num < min)
            {
                min = num;
                minIndex = i;
            }

            if (num > max)
            {
                max = num;
                maxIndex = i;
            }
        }

        if (maxIndex < minIndex)
        {
            (maxIndex, minIndex) = (minIndex, maxIndex);

        }

        var aroundRemoving = minIndex + (nums.Length - maxIndex) + 1;
        var leftRemoving = maxIndex + 1;
        var rightRemoving = nums.Length - minIndex;

        return Math.Min(aroundRemoving, Math.Min(leftRemoving, rightRemoving));
    }

    public int CountGoodSubstrings(string s)
    {
        if (s.Length < 3) return 0;

        var result = 0;

        var left = 0;
        var right = 2;

        while (right < s.Length)
        {
            if (s[left] != s[left + 1] && s[left + 1] != s[right] && s[left] != s[right])
                result++;

            left++;
            right++;
        }

        return result;
    }

    public int LongestSubarray(int[] nums)
    {
        var left = 0;
        var right = 0;

        var zeroes = 0;
        var max = 0;

        while (right < nums.Length)
        {
            if (nums[right] == 0) zeroes++;

            while (zeroes > 1 && left <= right)
            {
                if (nums[left] == 0) zeroes--;
                left++;
            }

            max = Math.Max(max, right - left);
            right++;
        }

        return max;
    }

    public int LongestOnes(int[] nums, int k)
    {
        var left = 0;
        var right = 0;

        var zeroes = 0;
        var max = 0;

        while (right < nums.Length)
        {
            if (nums[right] == 0) zeroes++;

            while (zeroes > k && left <= right)
            {
                if (nums[left] == 0) zeroes--;
                left++;
            }

            max = Math.Max(max, right - left + 1);
            right++;
        }

        return max;
    }

    public int MinLength(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (stack.TryPeek(out var top) && (top == 'A' && c == 'B') || (top == 'C' && c == 'D'))
            {
                stack.Pop();
            }
            else stack.Push(c);
        }

        return stack.Count;
    }

    public bool CheckGoodInteger(int n)
    {
        var sum = 0;
        var squareSum = 0;

        while (n > 0)
        {
            var reminder = n % 10;
            sum += reminder;
            squareSum += reminder * reminder;
            n /= 10;
        }

        return squareSum - sum >= 50;
    }

    public string ShortestBeautifulSubstring(string s, int k)
    {
        var left = 0;

        while (left < s.Length && s[left] == '0')
            left++;

        var right = left;

        var ones = 0;

        while (right < s.Length && ones < k)
        {
            if (s[right++] == '1') ones++;
        }

        var resultLeft = left;
        var resultRight = right - 1;

        if (right >= s.Length && ones < k) return string.Empty;

        for (int i = right; i < s.Length; i++)
        {
            if (s[i] == '1') ones++;

            while (left <= i && (ones > k || s[left] == '0'))
            {
                if (s[left] == '1') ones--;
                left++;
            }

            if (ones == k)
            {
                if (i - left > resultRight - resultLeft) continue;

                var minStr = s.Substring(resultLeft, resultRight - resultLeft + 1);
                var currentStr = s.Substring(left, i - left + 1);

                if (currentStr.CompareTo(minStr) < 0 || minStr.Length > currentStr.Length)
                {
                    resultRight = i;
                    resultLeft = left;
                }
            }
        }

        return s.Substring(resultLeft, resultRight - resultLeft + 1);
    }

    public string RemoveDuplicateLetters(string s)
    {
        var frequence = new int[26];

        foreach (var c in s)
        {
            frequence[c - 'a']++;
        }

        var stack = new Stack<char>();
        var letters = new bool[26];

        foreach (var c in s)
        {
            var index = c - 'a';
            frequence[index]--;

            if (letters[index]) continue;
            while (stack.Count > 0 && stack.Peek() > c && frequence[stack.Peek() - 'a'] > 0)
            {
                letters[stack.Pop() - 'a'] = false;
            }

            stack.Push(c);
            letters[index] = true;
        }

        var result = new char[stack.Count];

        for (int i = result.Length - 1; i >= 0; i--)
        {
            result[i] = stack.Pop();
        }

        return new string(result);
    }

    public int Calculate1(string s)
    {
        var result = 0;
        var index = 0;

        while (index < s.Length)
        {
            result += Calculate1Recursion(ref index, s);
            index++;
        }

        return result;
    }

    private int Calculate1Recursion(ref int index, string s)
    {
        var result = 0;

        while (index < s.Length && s[index] != ')')
        {
            while (index < s.Length && s[index] == ' ')
                index++;

            if (index >= s.Length || s[index] == ')')
                break;

            var isNegative = s[index] == '-';

            if (s[index] == '+' || s[index] == '-')
                index++;

            while (index < s.Length && s[index] == ' ')
            {
                index++;
            }

            if (index >= s.Length || s[index] == ')')
                break;

            if (s[index] == '(')
            {
                index++;
                var sum = Calculate1Recursion(ref index, s);
                if (isNegative) result -= sum;
                else result += sum;
                index++;
                continue;
            }

            var num = s[index] - '0';
            while (++index < s.Length && char.IsDigit(s[index]))
            {
                num *= 10;
                num += s[index] - '0';
            }

            if (isNegative) result -= num;
            else result += num;
        }

        return result;
    }

    public int MissingMultiple(int[] nums, int k)
    {
        var arr = new bool[101];
        var ratio = k;

        foreach (var n in nums)
        {
            arr[n] = true;
        }

        while (k < arr.Length)
        {
            if (!arr[k]) return k;
            k += ratio;
        }

        return k;
    }

    public string RemoveDuplicates(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (stack.TryPeek(out var top) && top == c)
                stack.Pop();
            else
                stack.Push(c);
        }

        var result = new char[stack.Count];

        for (int i = result.Length - 1; i >= 0; i--)
        {
            result[i] = stack.Pop();
        }

        return new string(result);
    }

    public int LongestZigZag(TreeNode root)
    {
        var leftLength = LongestZigZagRecursion(root.left, true, 0);
        var rightLength = LongestZigZagRecursion(root.right, false, 0);

        return Math.Max(leftLength, rightLength);
    }

    private int LongestZigZagRecursion(TreeNode node, bool isLeft, int length)
    {
        if (node == null) return length;

        var leftLength = LongestZigZagRecursion(node.left, true, isLeft ? 0 : length + 1);
        var rightLength = LongestZigZagRecursion(node.right, false, !isLeft ? 0 : length + 1);

        return Math.Max(leftLength, rightLength);
    }

    public bool CheckDivisibility(int n)
    {
        var sum = 0;
        var product = 1;

        var temp = n;

        while (temp > 0)
        {
            var reminder = temp % 10;
            sum += reminder;
            product *= reminder;
            temp /= 10;
        }

        return n % (sum + product) == 0;
    }

    public int Calculate(string s)
    {
        var numStack = new Stack<int>();
        var operationStack = new Stack<char>();

        var index = 0;
        while (index < s.Length)
        {
            var c = s[index];

            if (c == ' ')
            {
                index++;
                continue;
            }

            if (char.IsDigit(c))
            {
                var num = c - '0';

                while (++index < s.Length && char.IsDigit(s[index]))
                    num = num * 10 + (s[index] - '0');

                numStack.Push(num);
            }
            else
            {
                if (c == '+' || c == '-')
                {
                    index++;
                    operationStack.Push(c);
                }
                else
                {
                    while (s[++index] == ' ') ;

                    var num = s[index] - '0';

                    while (++index < s.Length && char.IsDigit(s[index]))
                        num = num * 10 + (s[index] - '0');

                    if (c == '*') numStack.Push(num * numStack.Pop());
                    else numStack.Push(numStack.Pop() / num);
                }
            }
        }

        var numStack2 = new Stack<int>(numStack);
        var operationStack2 = new Stack<char>(operationStack);

        while (operationStack2.Count > 0)
        {
            var num2 = numStack2.Pop();
            var operation = operationStack2.Pop();
            var num1 = numStack2.Pop();

            if (operation == '+') numStack2.Push(num2 + num1);
            else numStack2.Push(num2 - num1);
        }

        return numStack2.Peek();
    }

    public int[] AsteroidCollision(int[] asteroids)
    {
        var stack = new Stack<int>();

        foreach (var asteroid in asteroids)
        {
            if (stack.Count > 0)
            {
                var needToAdd = true;
                while (stack.Count > 0 && (stack.Peek() > 0 && asteroid < 0))
                {
                    var last = stack.Peek();

                    if (Math.Abs(last) < Math.Abs(asteroid))
                    {
                        stack.Pop();
                    }
                    else if (Math.Abs(last) > Math.Abs(asteroid))
                    {
                        needToAdd = false;
                        break;
                    }
                    else if (Math.Abs(last) == Math.Abs(asteroid))
                    {
                        stack.Pop();
                        needToAdd = false;
                        break;
                    }
                }

                if (needToAdd) stack.Push(asteroid);
            }
            else
            {
                stack.Push(asteroid);
            }
        }

        var result = new int[stack.Count];

        for (int i = result.Length - 1; i >= 0; i--)
        {
            result[i] = stack.Pop();
        }

        return result;
    }

    public int[] ResultArray(int[] nums)
    {
        Span<int> arr1 = stackalloc int[nums.Length];
        Span<int> arr2 = stackalloc int[nums.Length];

        var pointer1 = 0;
        var pointer2 = 0;

        arr1[pointer1] = nums[0];
        arr2[pointer2] = nums[1];

        for (int i = 2; i < nums.Length; i++)
        {
            var n = nums[i];
            if (arr1[pointer1] > arr2[pointer2]) arr1[++pointer1] = n;
            else arr2[++pointer2] = n;
        }

        var numsPointer = 0;

        for (int i = 0; i <= pointer1; i++)
            nums[numsPointer++] = arr1[i];

        for (int i = 0; i <= pointer2; i++)
            nums[numsPointer++] = arr2[i];

        return nums;
    }

    public int MaxNumberOfFamilies(int n, int[][] reservedSeats)
    {
        const int FAMILY_SEAT_COUNT = 4;

        var result = 0;

        var rows = new Dictionary<int, bool[]>();

        foreach (var seat in reservedSeats)
        {
            var row = seat[0] - 1;
            if (!rows.ContainsKey(row)) rows.Add(row, new bool[10]);

            rows[row][seat[1] - 1] = true;
        }

        foreach (var pair in rows)
        {
            var left = 1;
            var right = 1;

            while (right < pair.Value.Length - 1)
            {
                if (!pair.Value[right])
                {
                    if (right - left + 1 == FAMILY_SEAT_COUNT)
                    {
                        result++;
                        left += 4;
                        right = left;
                        continue;
                    }
                }
                else
                {
                    left += 2;
                    right = left;
                    continue;
                }

                right++;
            }
        }

        result += (n - rows.Count) * 2;

        return result;
    }

    public bool ValidDigit(int n, int x)
    {
        var hasX = false;

        while (n >= 10)
        {
            var reminder = n % 10;
            if (reminder == x) hasX = true;
            n /= 10;
        }

        return hasX && n != x;
    }

    public int[][] SpiralMatrix(int m, int n, ListNode head)
    {
        var result = new int[m][];

        for (int i = 0; i < m; i++)
        {
            result[i] = [.. Enumerable.Repeat(-1, n)];
        }

        var top = 0;
        var right = n - 1;
        var bottom = m - 1;
        var left = 0;

        var headpPointer = head;
        while (headpPointer != null)
        {
            for (int i = left; i <= right && headpPointer != null; i++)
            {
                result[top][i] = headpPointer.val;
                headpPointer = headpPointer.next;
            }

            top++;

            for (int i = top; i <= bottom && headpPointer != null; i++)
            {
                result[i][right] = headpPointer.val;
                headpPointer = headpPointer.next;
            }

            right--;

            for (int i = right; i >= left && headpPointer != null; i--)
            {
                result[bottom][i] = headpPointer.val;
                headpPointer = headpPointer.next;
            }

            bottom--;

            for (int i = bottom; i >= top && headpPointer != null; i--)
            {
                result[i][left] = headpPointer.val;
                headpPointer = headpPointer.next;
            }

            left++;
        }

        return result;
    }

    public int MaxLevelSum(TreeNode root)
    {
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        var maxSum = int.MinValue;
        var level = 0;

        var currentLevel = 0;
        while (queue.Count > 0)
        {
            ++currentLevel;
            var size = queue.Count;
            var currentSum = 0;

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();
                currentSum += node.val;

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }

            if (currentSum > maxSum)
            {
                maxSum = currentSum;
                level = currentLevel;
            }
        }

        return level;
    }

    public string DecodeString(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (c == ']')
            {
                var line = string.Empty;

                while (stack.TryPop(out var topChar) && topChar != '[')
                {
                    line = topChar + line;
                }

                var count = stack.Pop() - '0';
                var ratio = 10;

                while (stack.TryPeek(out var topChar) && char.IsDigit(topChar))
                {
                    var number = stack.Pop() - '0';
                    number *= ratio;
                    count += number;
                    ratio *= 10;
                }

                line = string.Join("", Enumerable.Repeat(line, count));

                foreach (var l in line)
                {
                    stack.Push(l);
                }
            }
            else
            {
                stack.Push(c);
            }
        }

        var result = new char[stack.Count];

        for (int i = result.Length - 1; i >= 0; i--)
        {
            result[i] = stack.Pop();
        }

        return new string(result);
    }

    public double Average(int[] salary)
    {
        if (salary.Length < 3) return 0;

        Array.Sort(salary);

        var sum = 0;

        for (int i = 1; i < salary.Length - 1; i++)
        {
            sum += salary[i];
        }

        return (double)sum / (salary.Length - 2);
    }

    public bool UniqueOccurrences(int[] arr)
    {
        var array = new int[2002];

        foreach (var n in arr)
        {
            array[n + 1000]++;
        }

        var array2 = new bool[2002];

        foreach (var n in array)
        {
            if (n == 0) continue;
            if (array2[n]) return false;
            array2[n] = true;
        }

        return true;
    }

    public int MaximumLengthSubstring(string s)
    {
        var letters = new int[26];

        var left = 0;
        var right = 0;

        var maxLength = 0;

        while (right < s.Length)
        {
            var index = s[right] - 'a';
            letters[index]++;

            if (letters[index] > 2)
            {
                while (letters[index] > 2)
                {
                    letters[s[left] - 'a']--;
                    left++;
                }
            }

            maxLength = Math.Max(maxLength, right - left + 1);

            right++;
        }

        return maxLength;
    }

    public int MaxDigitRange(int[] nums)
    {
        var ranges = new int[10];

        for (int i = 0; i < nums.Length; i++)
        {
            var temp = nums[i];
            var max = 0;
            var min = 10;

            while (temp > 0)
            {
                var rest = temp % 10;
                if (rest > max) max = rest;
                if (rest < min) min = rest;
                temp /= 10;
            }

            ranges[max - min] += nums[i];
        }

        var result = 0;

        for (int i = ranges.Length - 1; i >= 0; i--)
        {
            if (ranges[i] != 0)
            {
                result = ranges[i];
                break;
            }
        }

        return result;
    }

    public int[][] GenerateMatrix(int n)
    {
        var result = new int[n][];

        for (int i = 0; i < n; i++)
        {
            result[i] = new int[n];
        }

        var top = 0;
        var right = n - 1;
        var bottom = n - 1;
        var left = 0;

        var length = n * n;
        var index = 1;

        while (index <= length)
        {
            for (int i = left; i <= right; i++)
                result[top][i] = index++;

            top++;

            for (int i = top; i <= bottom; i++)
                result[i][right] = index++;

            right--;

            for (int i = right; i >= left; i--)
                result[bottom][i] = index++;

            bottom--;

            for (int i = bottom; i >= top; i--)
                result[i][left] = index++;

            left++;
        }

        return result;
    }

    public int MaxSubarrayLength(int[] nums, int k)
    {
        var dict = new Dictionary<int, int>();

        var maxLength = 0;

        var left = 0;
        var right = 0;

        while (right < nums.Length)
        {
            var n = nums[right];
            if (!dict.ContainsKey(n)) dict.Add(n, 1);
            else
            {
                dict[n]++;

                while (dict[n] > k)
                {
                    dict[nums[left]]--;
                    left++;
                }
            }

            var currentLength = right - left + 1;
            if (currentLength > maxLength) maxLength = currentLength;

            right++;
        }

        return maxLength;
    }

    public int FirstMissingPositive(int[] nums)
    {
        var hashSet = new HashSet<int>(nums);
        var missingPossitiveNumber = 1;

        while (hashSet.Contains(missingPossitiveNumber))
            missingPossitiveNumber++;

        return missingPossitiveNumber;
    }

    public int MissingInteger(int[] nums)
    {
        var lsp = nums[0];

        if (nums.Length == 1)
            return lsp + 1;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i - 1] + 1 == nums[i])
                lsp += nums[i];
            else break;
        }

        Array.Sort(nums);

        foreach (var n in nums)
        {
            if (n < lsp) continue;
            if (n == lsp) lsp++;
            if (n > lsp) break;
        }

        return lsp;
    }

    public string RemoveStars(string s)
    {
        var stack = new Stack<char>();

        foreach (var c in s)
        {
            if (c == '*') stack.Pop();
            else stack.Push(c);
        }

        var charArray = new char[stack.Count];

        for (int i = charArray.Length - 1; i >= 0; i--)
        {
            charArray[i] = stack.Pop();
        }

        return new string(charArray);
    }

    public int MaxVowels(string s, int k)
    {
        var vowels = new HashSet<char>() { 'a', 'e', 'i', 'o', 'u' };
        var currentVowelsCount = 0;

        for (int i = 0; i < k; i++)
        {
            if (vowels.Contains(s[i])) currentVowelsCount++;
        }

        var maxVowelsCount = currentVowelsCount;

        var left = 0;
        var right = k - 1;

        while (right < s.Length - 1)
        {
            if (vowels.Contains(s[left])) currentVowelsCount--;
            left++;
            right++;
            if (vowels.Contains(s[right])) currentVowelsCount++;

            if (currentVowelsCount > maxVowelsCount) maxVowelsCount = currentVowelsCount;
        }

        return maxVowelsCount;
    }

    public int Compress(char[] chars)
    {
        var sb = new StringBuilder();

        var index = 0;

        while (index < chars.Length)
        {
            var c = chars[index];
            var count = 0;

            while (index < chars.Length && c == chars[index])
            {
                count++;
                index++;
            }

            sb.Append(c);
            if (count > 1) sb.Append(count);
        }

        for (int i = 0; i < sb.Length; i++)
        {
            chars[i] = sb[i];
        }

        return sb.Length;
    }

    public int MaxOperations(int[] nums, int k)
    {
        Array.Sort(nums);

        var left = 0;
        var right = nums.Length - 1;

        var result = 0;

        while (left < right)
        {
            var sum = nums[left] + nums[right];
            if (sum == k)
            {
                result++;
                left++;
                right--;
            }
            else if (sum < k) left++;
            else right--;
        }

        return result;
    }

    public ListNode OddEvenList(ListNode head)
    {
        if (head == null) return null;

        var evenPointer = head;
        var odd = head.next;
        var oddPointer = odd;

        while (oddPointer != null && evenPointer != null)
        {
            var next = oddPointer.next;

            if (next != null)
            {
                evenPointer.next = next;
                evenPointer = evenPointer.next;
            }

            oddPointer.next = oddPointer.next?.next;
            oddPointer = oddPointer.next;
        }

        evenPointer.next = odd;

        return head;
    }

    public ListNode DetectCycle(ListNode head)
    {
        var slowPointer = head;
        var fastPointer = head;

        while (slowPointer != null && fastPointer != null)
        {
            slowPointer = slowPointer.next;
            fastPointer = fastPointer.next?.next;

            if (fastPointer == slowPointer)
                break;
        }

        if (fastPointer == null) return null;

        slowPointer = head;

        while (slowPointer != fastPointer)
        {
            slowPointer = slowPointer.next;
            fastPointer = fastPointer.next;
        }

        return slowPointer;
    }

    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        var pointer = head;

        while (pointer.next != null)
        {
            var left = pointer.val;
            var right = pointer.next.val;

            while (left > 0 && right > 0)
            {
                if (left > right) left %= right;
                else right %= left;
            }

            pointer.next = new ListNode(left + right, pointer.next);
            pointer = pointer.next.next;
        }

        return head;
    }

    public ListNode MergeNodes(ListNode head)
    {
        if (head == null) return head;

        var result = new ListNode();
        var isOpen = false;

        var headPointer = head;
        var resultPointer = result;

        var currrentSum = 0;

        while (headPointer != null)
        {
            if (headPointer.val == 0 && !isOpen)
            {
                isOpen = true;
            }
            else if (headPointer.val == 0 && isOpen)
            {
                resultPointer.next = new ListNode(currrentSum);
                resultPointer = resultPointer.next;
                currrentSum = 0;
            }
            else
            {
                currrentSum += headPointer.val;
            }

            headPointer = headPointer.next;
        }

        return result.next;
    }

    public bool IsSubPath(ListNode head, TreeNode root)
    {
        if (root == null || head == null) return false;
        return IsSubPathDFS(head, root);
    }

    public bool IsSubPathDFS(ListNode head, TreeNode node)
    {
        if (node == null) return false;
        if (head.val == node.val && IsCorrectWay(head, node))
            return true;

        return IsSubPathDFS(head, node.left) || IsSubPathDFS(head, node.right);
    }

    public bool IsCorrectWay(ListNode head, TreeNode node)
    {
        if (node == null || head.val != node.val) return false;
        if (head.next == null) return true;
        return IsCorrectWay(head.next, node.left) || IsCorrectWay(head.next, node.right);
    }


    public int CountPrimes(int n)
    {
        if (n < 2) return 0;

        Span<bool> notPrimes = stackalloc bool[n];

        notPrimes[0] = true;
        notPrimes[1] = true;

        for (int i = 2; i < n; i++)
        {
            if (!notPrimes[i])
            {
                for (int j = i * 2; j < n; j += i)
                {
                    notPrimes[j] = true;
                }
            }
        }

        var result = notPrimes.Count(false);

        return result;
    }

    public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
    {
        var index = 0;

        var list1Pointer = list1;

        ListNode left = null;

        while (index <= b)
        {
            if (index == a - 1)
            {
                left = list1Pointer;
            }

            list1Pointer = list1Pointer.next;
            index++;
        }

        var list2Pointer = list2;

        while (list2Pointer.next != null)
        {
            list2Pointer = list2Pointer.next;
        }

        list2Pointer.next = list1Pointer;
        left.next = list2;

        return list1;
    }

    public ListNode ModifiedList(int[] nums, ListNode head)
    {
        var hashset = new HashSet<int>(nums);

        while (hashset.Contains(head.val))
        {
            head = head.next;
        }

        var pointer = head;

        while (pointer.next != null)
        {
            if (hashset.Contains(pointer.next.val))
            {
                pointer.next = pointer.next.next;
            }
            else
            {
                pointer = pointer.next;
            }
        }

        return head;
    }

    public int SmallestNumber(int n, int t)
    {
        for (int i = n; i < n + 10; i++)
        {
            var number = i;
            var product = 1;

            while (number > 0)
            {
                product *= number % 10;
                number /= 10;
            }

            if (product % t == 0) return i;
        }

        return -1;
    }

    public int LastStoneWeight(int[] stones)
    {
        var queue = new PriorityQueue<int, int>();

        foreach (var stone in stones)
        {
            queue.Enqueue(stone, -stone);
        }

        while (queue.Count > 1)
        {
            var first = queue.Dequeue();
            var second = queue.Dequeue();

            var current = first - second;

            if (current > 0) queue.Enqueue(current, -current);
        }

        return queue.Count == 0 ? 0 : queue.Peek();
    }

    public IList<int> FindMissingElements(int[] nums)
    {
        var result = new List<int>();
        Array.Sort(nums);

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1] + 1) continue;
            result.AddRange(Enumerable.Sequence(nums[i - 1] + 1, nums[i] - 1, 1));
        }

        return result;
    }

    public string ReorderSpaces(string text)
    {
        var words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 1)
            return words[0] + string.Join("", Enumerable.Repeat(" ", text.Length - words[0].Length));

        var spaces = 0;

        foreach (var c in text)
        {
            if (c == ' ') spaces++;
        }

        var space = spaces / (words.Length - 1);
        var sb = new StringBuilder(text.Length);

        foreach (var word in words)
        {
            sb.Append(word);

            if (spaces > 0) sb.Append(string.Join("", Enumerable.Repeat(" ", space <= spaces ? space : spaces)));
            spaces -= space;
        }

        if (spaces > 0)
        {
            sb.Append(string.Join("", Enumerable.Repeat(" ", spaces)));
        }

        return sb.ToString();
    }

    public IList<string> FullJustify(string[] words, int maxWidth)
    {
        var result = new List<string>();
        var currentStr = new List<string>();
        var wordIndex = 0;
        var currentLength = 0;

        while (wordIndex < words.Length)
        {
            if (words[wordIndex].Length + currentLength + currentStr.Count - 1 >= maxWidth)
            {
                var line = string.Empty;

                var fullSpaceLength = maxWidth - currentLength;

                if (currentStr.Count == 1)
                {
                    line += currentStr[0];
                    if (line.Length < maxWidth)
                        line += string.Join("", Enumerable.Repeat(" ", fullSpaceLength));
                }
                else
                {
                    for (int i = 0; i < currentStr.Count; i++)
                    {
                        var space = (int)Math.Ceiling((double)fullSpaceLength / (currentStr.Count - 1 - i));

                        line += currentStr[i];
                        if (line.Length < maxWidth)
                            line += string.Join("", Enumerable.Repeat(" ", space));

                        fullSpaceLength -= space;
                    }
                }

                result.Add(line);

                currentStr.Clear();
                currentLength = 0;
            }
            else
            {
                currentStr.Add(words[wordIndex]);
                currentLength += words[wordIndex].Length;
                wordIndex++;
            }
        }

        if (currentStr.Count > 0)
        {
            var line = string.Join(" ", currentStr);
            line += string.Join("", Enumerable.Repeat(" ", maxWidth - line.Length));
            result.Add(line);
        }

        return result;
    }

    public int TimeRequiredToBuy(int[] tickets, int k)
    {
        var queue = new Queue<(int index, int ticketCount)>();

        for (int i = 0; i < tickets.Length; i++)
        {
            queue.Enqueue((i, tickets[i]));
        }

        var result = 0;

        while (queue.Count > 0)
        {
            var (index, ticketCount) = queue.Dequeue();
            result++;
            ticketCount--;

            if (index == k && ticketCount == 0) return result;
            if (ticketCount > 0) queue.Enqueue((index, ticketCount));
        }

        return result;
    }

    public int NumIdenticalPairs(int[] nums)
    {
        var array = new int[101];

        foreach (var n in nums)
        {
            array[n]++;
        }

        var result = 0;

        for (int i = 0; i < array.Length; i++)
        {
            result += array[i] * (array[i] - 1) / 2;
        }

        return result;
    }

    public int CountStudents(int[] students, int[] sandwiches)
    {
        var queue = new Queue<int>();
        var stack = new Stack<int>();

        for (int i = 0; i < students.Length; i++)
        {
            queue.Enqueue(students[i]);
            stack.Push(sandwiches[sandwiches.Length - i - 1]);
        }

        while (stack.Count > 0 && queue.Count > 0)
        {
            var size = queue.Count;
            var isLock = true;

            for (int i = 0; i < size; i++)
            {
                var student = queue.Dequeue();
                if (student != stack.Peek())
                    queue.Enqueue(student);
                else
                {
                    stack.Pop();
                    isLock = false;
                }
            }

            if (isLock) break;
        }

        return queue.Count;
    }

    public int CountDistinctLetters1(string text)
    {
        var lowLetters = new int[26];

        foreach (var symbol in text)
        {
            if (char.IsLetter(symbol))
                lowLetters[char.ToLower(symbol) - 'a']++;
        }

        var result = 0;

        for (int i = 0; i < 26; i++)
        {
            if (lowLetters[i] > 0) result++;
        }

        return result;
    }

    public int LargestRectangleArea(int[] heights)
    {
        var max = 0;
        var stack = new Stack<int>();

        for (int i = 0; i <= heights.Length; i++)
        {
            var height = i < heights.Length ? heights[i] : 0;

            while (stack.Count > 0 && heights[stack.Peek()] > height)
            {
                var current = heights[stack.Pop()];
                var previousIndex = stack.Count == 0 ? -1 : stack.Peek();

                max = Math.Max(max, current * (i - 1 - previousIndex));
            }

            stack.Push(i);
        }

        return max;
    }

    public int MinimumPushes2(string word)
    {
        var letters = new int[26];

        foreach (var letter in word)
            letters[letter - 'a']++;

        Array.Sort(letters);

        var result = 0;
        var usedButtons = 0;

        for (int i = letters.Length - 1; i >= 0; i--)
        {
            if (letters[i] == 0) continue;
            result += letters[i] * (usedButtons++ / 8 + 1);
        }

        return result;
    }

    public int MinimumPushes(string word)
    {
        int result = 0;

        int length = word.Length;

        for (int i = 0; i < length; i++)
        {
            result += (int)(i * 0.125) + 1;
        }

        return result;
    }

    public int[] DailyTemperatures(int[] temperatures)
    {
        var stack = new Stack<int>();
        var result = new int[temperatures.Length];

        for (int i = 0; i < temperatures.Length; i++)
        {
            while (stack.Count > 0 && temperatures[stack.Peek()] < temperatures[i])
            {
                var index = stack.Pop();
                result[index] = i - index;
            }

            stack.Push(i);
        }

        return result;
    }

    public int FindSpecialInteger(int[] arr)
    {
        var array = new int[100001];

        foreach (var n in arr)
        {
            array[n]++;
        }

        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == 0) continue;
            if ((double)array[i] / arr.Length * 100 > 25) return i;
        }

        return -1;
    }

    public int NumberOfSteps(int num)
    {
        var result = 0;

        while (num > 0)
        {
            if (num % 2 == 0) num /= 2;
            else num--;

            result++;
        }

        return result;
    }

    public int MaximumWealth(int[][] accounts)
    {
        var result = 0;

        foreach (var account in accounts)
            result = Math.Max(result, account.Sum());

        return result;
    }

    public string SmallestPalindrome(string s)
    {
        if (s.Length == 1) return s;

        var letters = new int[26];

        foreach (var letter in s)
        {
            letters[letter - 'a']++;
        }

        Span<char> result = stackalloc char[s.Length];

        var left = 0;
        var right = result.Length - 1;

        for (int i = 0; i < 26; i++)
        {
            if (letters[i] == 0) continue;

            var letter = (char)(i + 'a');

            while (letters[i] != 0)
            {
                if (letters[i] == 1)
                {
                    result[result.Length / 2] = letter;
                    letters[i]--;
                }
                else
                {
                    result[left] = letter;
                    result[right] = letter;

                    left++;
                    right--;

                    letters[i] -= 2;
                }
            }

        }

        return result.ToString();
    }

    public int[] FinalPrices(int[] prices)
    {
        for (int i = 0; i < prices.Length; i++)
        {
            var price = prices[i];
            for (int j = i + 1; j < prices.Length; j++)
            {
                if (prices[j] <= prices[i])
                {
                    price -= prices[j];
                    break;
                }
            }

            prices[i] = price;
        }

        return prices;
    }

    public int[] ExclusiveTime(int n, IList<string> logs)
    {
        var result = new int[n];
        var stack = new Stack<int>();

        var start = 0;

        foreach (var log in logs)
        {
            var temp = log.Split(':');
            var pod = int.Parse(temp[0]);
            var time = int.Parse(temp[2]);

            if (temp[1] == "start")
            {
                if (stack.Count > 0)
                {
                    result[stack.Peek()] += time - start;
                }

                stack.Push(pod);
                start = time;
            }
            else
            {
                var lastPod = stack.Pop();
                result[lastPod] += time - start + 1;
                start = time + 1;
            }
        }

        return result;
    }

    public int MaxProduct(int[] nums)
    {
        var max = 0;
        var prevMax = 0;

        foreach (var num in nums)
        {
            if (num > max)
            {
                prevMax = max;
                max = num;
            }
            else if (num > prevMax) prevMax = num;
        }

        return (max - 1) * (prevMax - 1);
    }

    public int MaximumProduct(int[] nums)
    {
        var result = int.MinValue;
        Array.Sort(nums);

        for (int i = 0; i < nums.Length - 2; i++)
        {
            var left = i + 1;
            var right = nums.Length - 1;

            while (left < right)
            {
                var product = nums[i] * nums[left] * nums[right];

                if (product > result) result = product;

                if (product < result) left++;
                else right--;
            }
        }

        return result;
    }

    public IList<IList<int>> FourSum(int[] nums, int target)
    {
        var result = new List<IList<int>>();
        Array.Sort(nums);

        for (int i = 0; i < nums.Length - 3; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1]) continue;

            for (int j = i + 1; j < nums.Length - 2; j++)
            {
                if (j > i + 1 && nums[j] == nums[j - 1]) continue;

                var innerLeft = j + 1;
                var innerRight = nums.Length - 1;

                while (innerLeft < innerRight)
                {
                    if (innerLeft > j + 1 && nums[innerLeft] == nums[innerLeft - 1])
                    {
                        innerLeft++;
                        continue;
                    }

                    if (innerRight < nums.Length - 1 && nums[innerRight] == nums[innerRight + 1])
                    {
                        innerRight--;
                        continue;
                    }

                    long sum = (long)nums[i] + nums[j] + nums[innerLeft] + nums[innerRight];
                    if (sum == target)
                    {
                        result.Add([nums[i], nums[j], nums[innerLeft], nums[innerRight]]);
                    }

                    if (sum <= target) innerLeft++;
                    else innerRight--;
                }
            }
        }

        return result;
    }

    public int MaxProduct(int n)
    {
        var prevMax = 0;
        var max = 0;

        while (n > 0)
        {
            var number = n % 10;
            if (number > max)
            {
                prevMax = max;
                max = number;
            }
            else if (number > prevMax)
            {
                prevMax = number;
            }

            n /= 10;
        }

        return max * prevMax;
    }

    public bool DivisorGame(int n)
    {
        return n % 2 == 0;
    }

    public bool CanJump(int[] nums)
    {
        var canReach = new bool[nums.Length];
        canReach[0] = true;

        for (int i = 0; i < nums.Length; i++)
        {
            if (!canReach[i]) continue;

            for (int j = 1; j <= nums[i]; j++)
            {
                var index = j + i;
                if (index >= nums.Length) break;
                canReach[index] = true;
            }
        }

        return canReach[^1];
    }

    // Not solved
    public int Trap2(int[] height)
    {
        var result = 0;
        var stack = new Stack<int>();

        var left = 0;
        var right = 1;

        while (right < height.Length)
        {
            if (height[left] > height[right])
            {
                stack.Push(height[right]);
            }
            else
            {
                if (stack.Count == 0)
                {
                    height[left] = height[right];
                }
                else
                {
                    while (stack.Count > 0)
                    {
                        result += height[left] - stack.Pop();
                    }
                }

                left = right;
            }

            right++;
        }

        if (stack.Count == 0) return result;

        var lastHeight = stack.Pop();
        right--;

        while (stack.Count > 0 && stack.Peek() < lastHeight)
        {
            stack.Pop();
            right--;
        }

        left = right;

        while (stack.Count > 0)
        {
            left--;
            if (height[left] >= height[right])
            {
                while (stack.Count > 0 && right > left)
                {
                    result += height[left] - stack.Pop();
                    right--;
                }
            }
        }

        return result;
    }

    public bool SearchMatrix(int[][] matrix, int target)
    {
        var row = 0;
        var column = matrix[0].Length - 1;

        while (row < matrix.Length && column >= 0)
        {
            if (matrix[row][column] == target) return true;
            else if (matrix[row][column] < target) row++;
            else column--;
        }

        return false;
    }

    public int LongestValidParentheses(string s)
    {
        var stack = new Stack<int>();
        var max = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '(')
            {
                stack.Push(i);
            }
            else
            {
                if (stack.Count == 0 || s[stack.Peek()] == ')')
                {
                    stack.Push(i);
                    continue;
                }

                stack.Pop();

                var lastIndex = stack.Count == 0 ? -1 : stack.Peek();
                max = Math.Max(max, i - lastIndex);
            }
        }

        return max;
    }

    public IList<string> CommonChars(string[] words)
    {
        var letters = new int[26];

        for (int i = 0; i < words[0].Length; i++)
        {
            letters[words[0][i] - 'a']++;
        }

        for (int i = 1; i < words.Length; i++)
        {
            var temp = new int[26];

            foreach (var letter in words[i])
            {
                temp[letter - 'a']++;
            }

            for (int j = 0; j < temp.Length; j++)
            {
                if (temp[j] < letters[j])
                {
                    letters[j] = temp[j];
                }
            }
        }

        var result = new List<string>();

        for (int i = 0; i < letters.Length; i++)
        {
            while (letters[i] > 0)
            {
                result.Add(((char)('a' + i)).ToString());
                letters[i]--;
            }
        }

        return result;
    }

    public bool ValidMountainArray(int[] arr)
    {
        var peakValue = -1;
        var peakIndex = -1;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > peakValue)
            {
                peakValue = arr[i];
                peakIndex = i;
            }
        }

        var isLeftSideValid = false;
        var isRightSideValid = false;

        var prevLeft = peakValue;
        var prevRight = peakValue;

        for (int i = peakIndex - 1; i >= 0; i--)
        {
            if (arr[i] >= prevLeft) return false;
            prevLeft = arr[i];
            if (i == 0) isLeftSideValid = true;
        }

        for (int i = peakIndex + 1; i < arr.Length; i++)
        {
            if (arr[i] >= prevRight) return false;
            prevRight = arr[i];
            if (i == arr.Length - 1) isRightSideValid = true;
        }

        return isLeftSideValid && isRightSideValid;
    }

    public int MaxSubArray(int[] nums)
    {
        if (nums.Length == 1) return nums[0];

        var dp = new int[nums.Length];

        dp[0] = nums[0];
        dp[1] = Math.Max(nums[0] + nums[1], nums[1]);

        var maxSum = Math.Max(dp[0], dp[1]);

        for (int i = 2; i < nums.Length; i++)
        {
            dp[i] = Math.Max(nums[i], nums[i] + dp[i - 1]);
            if (dp[i] > maxSum) maxSum = dp[i];
        }

        return maxSum;
    }

    public int[] RelativeSortArray(int[] arr1, int[] arr2)
    {
        var counts = new int[1001];

        foreach (var n in arr1)
        {
            counts[n]++;
        }

        var result = new int[arr1.Length];
        var index = 0;

        foreach (var n in arr2)
        {
            var size = counts[n];
            for (int i = 0; i < size; i++)
            {
                result[index] = n;
                counts[n]--;
                index++;
            }
        }

        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] == 0) continue;

            for (int j = 0; j < counts[i]; j++)
            {
                result[index++] = i;
            }
        }

        return result;
    }

    public IList<string> TopKFrequent(string[] words, int k)
    {
        var counts = new Dictionary<string, int>();

        foreach (var word in words)
        {
            if (counts.ContainsKey(word)) counts[word]++;
            else counts[word] = 1;
        }

        var buckets = new List<string>[words.Length];

        foreach (var pair in counts)
        {
            if (buckets[pair.Value] == null) buckets[pair.Value] = [pair.Key];
            else buckets[pair.Value].Add(pair.Key);
        }

        var result = new List<string>();
        for (int i = buckets.Length - 1; i >= 0 && k > 0; i--)
        {
            if (buckets[i] != null)
            {
                buckets[i].Sort();
                for (int j = 0; j < buckets[i].Count && k > 0; j++)
                {
                    result.Add(buckets[i][j]);
                    k--;
                }
            }
        }

        return result;
    }

    public int CountFound(int[] nums, int[] queries)
    {
        var result = 0;

        for (int i = 0; i < queries.Length; i++)
        {
            var target = queries[i];

            var left = 0;
            var right = nums.Length - 1;

            while (left <= right)
            {
                var mid = left + (right - left) / 2;
                if (nums[mid] == target)
                {
                    result++;
                    break;
                }

                if (nums[mid] > target) right = mid - 1;
                else left = mid + 1;
            }
        }

        return result;
    }

    public IList<IList<int>> ShiftGrid(int[][] grid, int k)
    {
        var rows = grid.Length;
        var columns = grid[0].Length;

        var count = k % (rows * columns);

        while (count > 0)
        {
            var oldCache = grid[rows - 1][columns - 1];

            for (int row = 0; row < rows; row++)
            {
                var newCache = grid[row][columns - 1];

                for (int column = columns - 1; column > 0; column--)
                {
                    grid[row][column] = grid[row][column - 1];
                }

                grid[row][0] = oldCache;
                oldCache = newCache;
            }

            count--;
        }

        return grid;
    }

    public int[] TopKFrequent1(int[] nums, int k)
    {
        var counts = new int[20002];

        foreach (var n in nums)
        {
            counts[n + 10001]++;
        }

        var buckets = new List<int>[counts.Length];

        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] > 0)
            {
                var bucketIndex = counts[i];
                if (buckets[bucketIndex] == null)
                {
                    buckets[bucketIndex] = [];
                }

                buckets[bucketIndex].Add(i - 10001);
            }
        }

        var result = new List<int>();

        for (int i = buckets.Length - 1; i >= 0 && result.Count < k; i--)
        {
            if (buckets[i] != null)
                result.AddRange(buckets[i]);
        }

        return result.ToArray();
    }

    public int MaximumGap(int[] nums)
    {
        if (nums.Length < 2) return 0;

        var max = nums[0];

        foreach (var n in nums)
        {
            if (n > max) max = n;
        }

        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            MaximumGapCounting(nums, exp);
        }

        var maxGap = int.MinValue;

        for (int i = 1; i < nums.Length; i++)
        {
            var gap = nums[i] - nums[i - 1];
            if (gap > maxGap) maxGap = gap;
        }

        return maxGap;
    }

    private void MaximumGapCounting(int[] nums, int exp)
    {
        var count = new int[10];
        var output = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++)
        {
            var digit = (nums[i] / exp) % 10;
            count[digit]++;
        }

        for (int i = 1; i < 10; i++)
        {
            count[i] += count[i - 1];
        }

        for (int i = nums.Length - 1; i >= 0; i--)
        {
            var digit = (nums[i] / exp) % 10;
            var positon = count[digit] - 1;
            output[positon] = nums[i];
            count[digit]--;
        }

        for (int i = 0; i < nums.Length; i++)
        {
            nums[i] = output[i];
        }
    }

    public int[] SmallestTrimmedNumbers(string[] nums, int[][] queries)
    {
        var result = new int[queries.Length];
        var length = nums.Length;
        var strLength = nums[0].Length;

        var indices = new int[length];
        for (int i = 0; i < length; i++)
            indices[i] = i;

        for (int i = 0; i < queries.Length; i++)
        {
            var k = queries[i][0];
            var trim = queries[i][1];

            var sortedIndices = (int[])indices.Clone();

            for (int position = strLength - 1; position >= strLength - trim; position--)
                SmallestTrimmedNumbersCountingSort(nums, sortedIndices, position);

            result[i] = sortedIndices[k - 1];
        }

        return result;
    }

    private void SmallestTrimmedNumbersCountingSort(string[] nums, int[] indices, int position)
    {
        var length = indices.Length;
        var count = new int[10];
        var output = new int[length];

        for (int i = 0; i < length; i++)
        {
            int digit = nums[indices[i]][position] - '0';
            count[digit]++;
        }

        for (int i = 1; i < 10; i++)
        {
            count[i] += count[i - 1];
        }

        for (int i = length - 1; i >= 0; i--)
        {
            int digit = nums[indices[i]][position] - '0';
            int pos = count[digit] - 1;
            output[pos] = indices[i];

            count[digit]--;
        }

        for (int i = 0; i < length; i++)
        {
            indices[i] = output[i];
        }
    }


    public IList<IList<int>> MinimumAbsDifference(int[] arr)
    {
        var min = arr[0];
        var max = arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] < min) min = arr[i];
            if (arr[i] > max) max = arr[i];
        }

        var tempArr = new bool[max - min + 1];

        foreach (var n in arr)
        {
            tempArr[Math.Abs(n - min)] = true;
        }

        var minDifference = int.MaxValue;

        var left = -1;

        while (left < 0)
        {
            left++;
            if (tempArr[left])
                break;
        }

        var right = left + 1;

        while (right < tempArr.Length)
        {
            if (tempArr[right])
            {
                var difference = right - left;
                if (difference < minDifference) minDifference = difference;
                left = right;
            }

            right++;
        }

        var result = new List<IList<int>>();

        for (int i = 0; i < tempArr.Length; i++)
        {
            var pairIndex = i + minDifference;
            if (pairIndex >= tempArr.Length) break;
            if (tempArr[i] && tempArr[pairIndex])
            {
                result.Add([min + i, min + pairIndex]);
            }
        }


        return result;
    }

    public void SortColors2(int[] nums)
    {
        var zeros = 0;
        var ones = 0;
        var twos = 0;

        foreach (var n in nums)
        {
            if (n == 0) zeros++;
            else if (n == 1) ones++;
            else twos++;
        }

        var index = 0;

        while (zeros != 0)
        {
            nums[index] = 0;
            zeros--;
            index++;
        }

        while (ones != 0)
        {
            nums[index] = 1;
            ones--;
            index++;
        }

        while (twos != 0)
        {
            nums[index] = 2;
            twos--;
            index++;
        }
    }

    public int FindGCD(int[] nums)
    {
        var min = int.MaxValue;
        var max = int.MinValue;

        foreach (var n in nums)
        {
            if (n < min) min = n;
            if (n > max) max = n;
        }

        var result = min;

        while (max % result != 0 || min % result != 0)
        {
            result--;
        }

        return result;
    }

    public int[] SortArray(int[] nums)
    {
        for (int i = nums.Length / 2 - 1; i >= 0; i--)
        {
            SortArrayMaxHeapify(nums, nums.Length, i);
        }

        for (int i = nums.Length - 1; i >= 0; i--)
        {
            var temp = nums[i];
            nums[i] = nums[0];
            nums[0] = temp;

            SortArrayMaxHeapify(nums, i, 0);
        }

        return nums;
    }

    private void SortArrayMaxHeapify(int[] nums, int heapSize, int index)
    {
        var left = 2 * index + 1;
        var right = 2 * index + 2;
        var largest = index;

        if (left < heapSize && nums[left] > nums[largest])
            largest = left;

        if (right < heapSize && nums[right] > nums[largest])
            largest = right;

        if (largest != index)
        {
            var temp = nums[index];
            nums[index] = nums[largest];
            nums[largest] = temp;
            SortArrayMaxHeapify(nums, heapSize, largest);
        }
    }

    public ListNode InsertionSortList(ListNode head)
    {
        var result = new ListNode();
        var headPointer = head;

        while (headPointer != null)
        {
            var resultPointer = result;

            while (resultPointer.next != null && resultPointer.next.val <= headPointer.val)
                resultPointer = resultPointer.next;

            var next = headPointer.next;
            headPointer.next = resultPointer.next;
            resultPointer.next = headPointer;
            headPointer = next;
        }

        return result.next;
    }

    public int[] SearchRange(int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            if (nums[mid] == target)
            {
                left = mid;
                while (left > 0 && nums[left - 1] == target)
                {
                    left--;
                }

                right = mid;
                while (right < nums.Length - 1 && nums[right + 1] == target)
                {
                    right++;
                }

                return [left, right];
            }

            if (nums[mid] > target) right = mid - 1;
            if (nums[mid] < target) left = mid + 1;
        }

        return [-1, -1];
    }

    public int[][] MatrixReshape(int[][] mat, int r, int c)
    {
        var rows = mat.Length;
        var columns = mat[0].Length;

        if (rows == r && columns == c) return mat;
        if (rows * columns != r * c) return mat;

        var result = new int[r][];

        for (int i = 0; i < r; i++)
        {
            result[i] = new int[c];
        }

        var currentRow = 0;
        var currentColumn = 0;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                result[currentRow][currentColumn++] = mat[row][column];
                if (currentColumn > c - 1)
                {
                    currentRow++;
                    currentColumn = 0;
                }
            }
        }

        return result;
    }

    public string IntToRoman(int num)
    {
        var dict = new Dictionary<int, string>
        {
            { 1, "I" },
            { 4, "IV" },
            { 5, "V" },
            { 9, "IX" },
            { 10, "X" },
            { 40, "XL" },
            { 50, "L" },
            { 90, "XC" },
            { 100, "C" },
            { 400, "CD" },
            { 500, "D" },
            { 900, "CM" },
            { 1000, "M" }
        };

        var result = string.Empty;
        var ratio = 1;

        while (num > 0)
        {
            var number = num % 10;

            if (number != 0)
            {
                number *= ratio;

                if (dict.TryGetValue(number, out var letter))
                {
                    result = dict[number] + result;
                }
                else
                {
                    var letters = string.Empty;
                    while (number > 0)
                    {
                        (int number, string letter) last = default;
                        foreach (var pair in dict)
                        {
                            if (pair.Key == number) last = (pair.Key, pair.Value);
                            if (pair.Key > number) break;
                            last = (pair.Key, pair.Value);
                        }

                        letters = letters + last.letter;
                        number -= last.number;
                    }

                    result = letters + result;
                }
            }

            ratio *= 10;
            num /= 10;
        }

        return result;
    }

    public IList<int> SequentialDigits(int low, int high)
    {
        var size = 0;
        var firstNumber = 0;

        var lowThreshold = low;

        while (lowThreshold > 0)
        {
            firstNumber = lowThreshold % 10;
            size++;
            lowThreshold /= 10;
        }

        var ratio = 1;
        for (int i = 0; i < size - 1; i++)
        {
            ratio *= 10;
            ratio += 1;
        }

        var currentNumber = firstNumber;
        var result = new List<int>();

        while (size < 10)
        {
            var isRightNumber = true;

            for (int i = 0; i < size - 1; i++)
            {
                currentNumber *= 10;
                currentNumber += ++firstNumber;
                if (currentNumber % 10 == 0)
                {
                    isRightNumber = false;
                    break;
                }
            }

            if (isRightNumber)
            {
                var startIndex = currentNumber % 10;

                for (int i = startIndex; i < 10; i++)
                {
                    if (currentNumber < low)
                    {
                        currentNumber += ratio;
                        continue;
                    }

                    if (currentNumber > high) break;
                    result.Add(currentNumber);
                    currentNumber += ratio;
                }
            }

            size++;

            ratio *= 10;
            ratio++;

            firstNumber = 1;
            currentNumber = firstNumber;
        }

        return result;
    }

    public string KthDistinct(string[] arr, int k)
    {
        var dict = new Dictionary<string, int>();

        foreach (var str in arr)
        {
            if (!dict.TryGetValue(str, out int value)) dict.Add(str, 1);
            else dict[str] = ++value;
        }

        foreach (var pair in dict)
        {
            if (pair.Value == 1)
            {
                if (--k == 0)
                    return pair.Key;
            }
        }

        return string.Empty;
    }

    public int[] ArrayRankTransform(int[] arr)
    {
        var temp = new int[arr.Length];
        Array.Copy(arr, temp, arr.Length);
        Array.Sort(temp);

        var dict = new Dictionary<int, int>();

        var rank = 1;
        for (int i = 0; i < temp.Length; i++)
        {
            if (!dict.ContainsKey(temp[i]))
                dict.Add(temp[i], rank++);
        }

        var result = new int[arr.Length];

        for (int i = 0; i < arr.Length; i++)
        {
            result[i] = dict[arr[i]];
        }

        return result;
    }

    public string SimplifyPath(string path)
    {
        var stack = new Stack<string>();
        var sb = new StringBuilder();
        var index = 0;

        while (index < path.Length)
        {
            if (path[index] != '/')
            {
                sb.Append(path[index]);
                index++;
            }
            else
            {
                SimplifyPathCheck(sb, stack);
                index++;
            }
        }

        SimplifyPathCheck(sb, stack);

        if (stack.Count == 0) return "/";

        while (stack.Count > 0)
        {
            sb.Insert(0, stack.Pop());
            sb.Insert(0, '/');
        }

        return sb.ToString();
    }

    private void SimplifyPathCheck(StringBuilder sb, Stack<string> stack)
    {
        var directory = sb.ToString();

        if (directory == "..")
        {
            stack.TryPop(out var dir);
        }
        else if (directory != "." && !string.IsNullOrWhiteSpace(directory))
            stack.Push(directory);

        sb.Clear();
    }

    public int DaysBetweenDates(string date1, string date2)
    {
        return (DateTime.Parse(date1) - DateTime.Parse(date2)).Days;
    }

    public string ThousandSeparator(int n)
    {
        if (n < 10) return n.ToString();

        var size = (int)Math.Floor(Math.Log10(n));
        size += size / 3 + 1;

        Span<char> span = stackalloc char[size];
        var count = 3;
        var index = size - 1;

        while (n > 0)
        {
            if (count == 0)
            {
                span[index--] = '.';
                count = 3;
            }

            var number = n % 10;
            span[index--] = (char)(number + '0');
            count--;

            n /= 10;
        }

        return new string(span);
    }

    public int FindLengthOfLCIS(int[] nums)
    {
        int result = 1;
        int current = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] > nums[i - 1])
            {
                current++;
                result = Math.Max(result, current);
            }
            else
            {
                current = 1;
            }
        }

        return result;
    }

    public long SumAndMultiply(int n)
    {
        long number = 0;
        int sum = 0;
        int ratio = 1;

        while (n > 0)
        {
            var rest = n % 10;

            if (rest != 0)
            {
                number += rest * ratio;
                sum += rest;
                ratio *= 10;
            }

            n /= 10;
        }

        return number * sum;
    }

    public int[][] Transpose(int[][] matrix)
    {
        var result = new int[matrix[0].Length][];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = new int[matrix.Length];
        }

        for (int row = 0; row < matrix.Length; row++)
        {
            for (int column = 0; column < matrix[row].Length; column++)
            {
                result[column][row] = matrix[row][column];
            }
        }

        return result;
    }

    public int DigitFrequencyScore(int n)
    {
        var result = 0;

        while (n > 0)
        {
            var num = n % 10;
            result += num;
            n /= 10;
        }

        return result;
    }
    public int ThreeSumClosest(int[] nums, int target)
    {
        Array.Sort(nums);

        var closestSum = nums[0] + nums[1] + nums[2];
        var closestDifference = Math.Abs(closestSum - target);

        if (closestSum == target) return closestSum;

        for (int i = 0; i < nums.Length - 2; i++)
        {
            var left = i + 1;
            var right = nums.Length - 1;

            while (left < right)
            {
                var sum = nums[i] + nums[left] + nums[right];
                if (sum == target) return sum;

                var difference = Math.Abs(sum - target);

                if (difference < closestDifference)
                {
                    closestDifference = difference;
                    closestSum = sum;
                }

                if (sum < target) left++;
                else right--;
            }
        }

        return closestSum;
    }

    public string FreqAlphabets(string s)
    {
        var result = string.Empty;
        var index = s.Length - 1;

        while (index >= 0)
        {
            if (s[index] == '#')
            {
                var letter = (char)(int.Parse($"{s[index - 2]}{s[index - 1]}") + 'a' - 1);
                result = letter + result;
                index -= 3;
            }
            else
            {
                var letter = (char)(int.Parse($"{s[index]}") + 'a' - 1);
                result = letter + result;
                index--;
            }
        }

        return result;
    }

    public bool FindSafeWalk(IList<IList<int>> grid, int health)
    {
        var rows = grid.Count;
        var columns = grid[0].Count;
        var startedLives = grid[0][0] == 1 ? health - 1 : health;

        if (startedLives == 0) return false;

        var directions = new (int rowShift, int columnShift)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
        var queue = new PriorityQueue<(int row, int column), int>();

        queue.Enqueue((0, 0), startedLives);

        var visited = new bool[rows, columns];
        visited[0, 0] = true;

        while (queue.Count > 0)
        {
            queue.TryDequeue(out var current, out var lives);
            lives = Math.Abs(lives);

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = rowShift + current.row;
                var shiftedColumn = columnShift + current.column;

                if (shiftedRow < 0 ||
                    shiftedColumn < 0 ||
                    shiftedRow >= rows ||
                    shiftedColumn >= columns ||
                    visited[shiftedRow, shiftedColumn] ||
                    (lives == 1 && grid[shiftedRow][shiftedColumn] == 1))
                    continue;

                if (shiftedRow == rows - 1 && shiftedColumn == columns - 1)
                    return true;

                var newLives = grid[shiftedRow][shiftedColumn] == 1 ? lives - 1 : lives;
                queue.Enqueue((shiftedRow, shiftedColumn), -newLives);
                visited[shiftedRow, shiftedColumn] = true;
            }
        }

        return false;
    }

    public int MaximumSafenessFactor(IList<IList<int>> grid)
    {
        if (grid[0][0] == 1) return 0;

        var length = grid.Count;
        var queue = new Queue<(int row, int column)>();

        var directions = new (int rowShift, int columnShift)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };
        var distances = new int[length, length];

        for (int i = 0; i < length; i++)
        {
            for (int j = 0; j < length; j++)
            {
                if (grid[i][j] == 1) queue.Enqueue((i, j));
                else distances[i, j] = int.MaxValue;
            }
        }

        while (queue.Count > 0)
        {
            var (row, column) = queue.Dequeue();
            int currentDistance = distances[row, column];

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = rowShift + row;
                var shiftedColumn = columnShift + column;

                if (shiftedRow < 0 ||
                    shiftedColumn < 0 ||
                    shiftedRow >= length ||
                    shiftedColumn >= length ||
                    grid[shiftedRow][shiftedColumn] == 1)
                    continue;

                int newDistance = currentDistance + 1;
                if (distances[shiftedRow, shiftedColumn] > newDistance)
                {
                    distances[shiftedRow, shiftedColumn] = newDistance;
                    queue.Enqueue((shiftedRow, shiftedColumn));
                }
            }
        }

        var left = 0;
        var right = length * length;
        var result = 0;

        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (MaximumSafenessFactorCanReach(distances, length, mid, directions))
            {
                result = mid;
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return result;
    }

    private bool MaximumSafenessFactorCanReach(int[,] dist, int length, int limit, (int rowShift, int columnShift)[] directions)
    {
        if (dist[0, 0] < limit || dist[length - 1, length - 1] < limit) return false;

        var visited = new bool[length, length];
        var queue = new Queue<(int row, int column)>();
        queue.Enqueue((0, 0));
        visited[0, 0] = true;

        while (queue.Count > 0)
        {
            var (row, column) = queue.Dequeue();
            if (row == length - 1 && column == length - 1) return true;

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = rowShift + row;
                var shiftedColumn = columnShift + column;

                if (shiftedRow < 0 ||
                    shiftedColumn < 0 ||
                    shiftedRow >= length ||
                    shiftedColumn >= length)
                    continue;

                if (!visited[shiftedRow, shiftedColumn] && dist[shiftedRow, shiftedColumn] >= limit)
                {
                    visited[shiftedRow, shiftedColumn] = true;
                    queue.Enqueue((shiftedRow, shiftedColumn));
                }
            }
        }

        return false;
    }

    public IList<IList<int>> LargeGroupPositions(string s)
    {
        var result = new List<IList<int>>();
        var left = 0;
        var right = 0;

        while (right < s.Length)
        {
            if (s[left] == s[right])
            {
                right++;
                continue;
            }
            else
            {
                if (right - 1 - left >= 2) result.Add([left, right - 1]);
                left = right;
                right++;
            }
        }

        if (right - 1 - left >= 2) result.Add([left, right - 1]);

        return result;
    }

    public IList<string> RemoveComments(string[] source)
    {
        var result = new List<string>();

        var sb = new StringBuilder();
        var isCommentBlock = false;

        foreach (var line in source)
        {
            var index = 0;
            while (index < line.Length)
            {
                var isLastChar = index == line.Length - 1;

                if (isCommentBlock && line[index] == '*' && !isLastChar && line[index + 1] == '/')
                {
                    isCommentBlock = false;
                    index += 2;
                    continue;
                }
                else if (isCommentBlock)
                {
                    index++;
                    continue;
                }
                else if (line[index] == '/' && !isLastChar && line[index + 1] == '/') break;
                else if (line[index] == '/' && !isLastChar && line[index + 1] == '*')
                {
                    isCommentBlock = true;
                    index += 2;
                    continue;
                }
                else
                {
                    sb.Append(line[index]);
                    index++;
                }
            }

            if (!isCommentBlock)
            {
                if (sb.Length > 0) result.Add(sb.ToString());
                sb.Clear();
            }
        }

        return result;
    }

    public int NumOfStrings(string[] patterns, string word)
    {
        int result = 0;

        foreach (var pattern in patterns)
        {
            if (word.Contains(pattern)) result++;
        }

        return result;
    }

    public int MaximumElementAfterDecrementingAndRearranging(int[] arr)
    {
        Array.Sort(arr);
        arr[0] = 1;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] - arr[i - 1] > 1)
            {
                arr[i] = arr[i - 1] + 1;
            }
        }

        return arr[^1];
    }

    public int LongestPalindrome(string s)
    {
        var dict = new Dictionary<char, int>();

        foreach (var letter in s)
        {
            if (dict.ContainsKey(letter)) dict[letter]++;
            else dict.Add(letter, 1);
        }

        var result = 0;

        foreach (var pair in dict)
        {
            result += (pair.Value / 2) * 2;
        }

        return s.Length > result ? result + 1 : result;
    }

    public AnotherNode Flatten(AnotherNode head)
    {
        if (head == null) return head;
        FlattenRecursion(head);
        return head;
    }

    public AnotherNode FlattenRecursion(AnotherNode node)
    {
        AnotherNode currentNode = node;

        while (currentNode != null)
        {
            if (currentNode.child != null)
            {
                var next = currentNode.next;
                currentNode.next = currentNode.child;
                currentNode.child.prev = currentNode;
                var lastNode = FlattenRecursion(currentNode.child);
                currentNode.child = null;
                currentNode = lastNode;
                currentNode.next = next;
                if (next != null) next.prev = currentNode;
                if (currentNode.next == null) return currentNode;
                currentNode = currentNode.next;
            }
            else if (currentNode.next == null) return currentNode;
            else
            {
                currentNode = currentNode.next;
            }
        }

        return null;
    }

    public TreeNode BstToGst(TreeNode root)
    {
        if (root == null) return root;
        var right = BstToGstDFS(root.right, 0);
        root.val += right;
        BstToGstDFS(root.left, root.val);

        return root;
    }

    private int BstToGstDFS(TreeNode node, int parentVal)
    {
        if (node == null)
            return parentVal;

        var right = BstToGstDFS(node.right, parentVal);
        node.val += right;
        var left = BstToGstDFS(node.left, node.val);

        return left;
    }

    public TreeNode ConvertBST(TreeNode root)
    {
        if (root == null) return root;
        var right = ConvertBSTDFS(root.right, 0);
        root.val += right;
        ConvertBSTDFS(root.left, root.val);

        return root;
    }

    private int ConvertBSTDFS(TreeNode node, int parentVal)
    {
        if (node == null)
            return parentVal;

        var right = ConvertBSTDFS(node.right, parentVal);
        node.val += right;
        var left = ConvertBSTDFS(node.left, node.val);

        return left;
    }

    public int RearrangeCharacters(string s, string target)
    {
        var result = int.MaxValue;

        Span<int> textLetters = stackalloc int[26];
        Span<int> targetLetters = stackalloc int[26];

        foreach (var letter in s)
        {
            textLetters[letter - 'a']++;
        }

        foreach (var letter in target)
        {
            if (textLetters[letter - 'a'] == 0) return 0;
            targetLetters[letter - 'a']++;
        }

        for (int i = 0; i < targetLetters.Length; i++)
        {
            if (targetLetters[i] == 0) continue;
            var count = textLetters[i] / targetLetters[i];
            if (count < result) result = count;
        }

        return result == int.MaxValue ? 0 : result;
    }

    private const string BALLOON = "balloon";

    public int MaxNumberOfBalloons(string text)
    {
        var result = int.MaxValue;

        var ballonLetters = new int[26];
        var textLetters = new int[26];

        foreach (var letter in text)
        {
            textLetters[letter - 'a']++;
        }

        foreach (var letter in BALLOON)
        {
            if (textLetters[letter - 'a'] == 0) return 0;
            ballonLetters[letter - 'a']++;
        }

        for (int i = 0; i < ballonLetters.Length; i++)
        {
            if (ballonLetters[i] == 0) continue;
            var count = textLetters[i] / ballonLetters[i];
            if (count < result) result = count;
        }

        return result == int.MaxValue ? 0 : result;
    }

    public int MaxIceCream(int[] costs, int coins)
    {
        Array.Sort(costs);

        var result = 0;

        for (int i = 0; i < costs.Length; i++)
        {
            if (coins - costs[i] >= 0)
            {
                result++;
                coins -= costs[i];
            }
            else if (coins == 0)
            {
                break;
            }
        }

        return result;
    }

    public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        ListNode reverseL1 = null;
        ListNode currentL1 = l1;

        while (currentL1 != null)
        {
            var next = currentL1.next;
            currentL1.next = reverseL1;
            reverseL1 = currentL1;
            currentL1 = next;
        }

        ListNode reverseL2 = null;
        ListNode currentL2 = l2;

        while (currentL2 != null)
        {
            var next = currentL2.next;
            currentL2.next = reverseL2;
            reverseL2 = currentL2;
            currentL2 = next;
        }

        var result = new ListNode();
        var resultPointer = result;
        var hasExtra = false;

        while (reverseL1 != null || reverseL2 != null)
        {
            var value = (reverseL1?.val ?? 0) + (reverseL2?.val ?? 0);
            if (hasExtra) value += 1;
            hasExtra = value / 10 > 0;
            resultPointer.next = new(value % 10);
            reverseL1 = reverseL1?.next;
            reverseL2 = reverseL2?.next;
            resultPointer = resultPointer.next;
        }

        if (hasExtra) resultPointer.next = new(1);

        ListNode reverseResult = null;
        ListNode currentResult = result.next;

        while (currentResult != null)
        {
            var next = currentResult.next;
            currentResult.next = reverseResult;
            reverseResult = currentResult;
            currentResult = next;
        }

        return reverseResult;
    }


    public int LargestAltitude(int[] gain)
    {
        int prefix = 0;
        int maxValue = prefix;

        foreach (int n in gain)
        {
            prefix = prefix + n;
            if (prefix > maxValue) maxValue = prefix;
        }

        return maxValue;
    }

    public int ReverseDegree(string s)
    {
        var result = 0;

        for (int i = 0; i < s.Length; i++)
        {
            result += (i + 1) * ('z' - s[i] + 1);
        }

        return result;
    }

    public string ProcessStr(string s)
    {
        var sb = new StringBuilder();

        foreach (var letter in s)
        {
            if (letter == '*')
            {
                if (sb.Length == 0) continue;
                sb.Remove(sb.Length - 1, 1);
            }
            else if (letter == '#')
            {
                if (sb.Length == 0) continue;
                sb.Append(sb);
            }
            else if (letter == '%')
            {
                if (sb.Length == 0) continue;
                for (int i = 0; i < sb.Length * 0.5; i++)
                {
                    (sb[sb.Length - i - 1], sb[i]) = (sb[i], sb[sb.Length - i - 1]);
                }
            }
            else sb.Append(letter);
        }

        return sb.ToString();
    }

    public string ReversePrefix(string s, int k)
    {
        var charArray = s.ToCharArray();

        for (int i = 0; i < k / 2; i++)
        {
            (charArray[i], charArray[k - i - 1]) = (charArray[k - i - 1], charArray[i]);
        }

        return new string(charArray);
    }

    public int PairSum(ListNode head)
    {
        var stack = new Stack<int>();
        var headPointer = head;

        while (headPointer != null)
        {
            stack.Push(headPointer.val);
            headPointer = headPointer.next;
        }

        headPointer = head;

        var length = stack.Count >> 1;
        var result = 0;

        for (int i = 0; i < length; i++)
        {
            var sum = headPointer.val + stack.Pop();
            if (sum > result) result = sum;
            headPointer = headPointer.next;
        }

        return result;
    }

    public string MapWordWeights(string[] words, int[] weights)
    {
        Span<char> span = stackalloc char[words.Length];

        for (int i = 0; i < words.Length; i++)
        {
            var value = 0;

            foreach (var letter in words[i])
            {
                value += weights[letter - 'a'];
            }

            span[i] = (char)('z' - (value % 26));
        }

        return span.ToString();
    }

    public string[] FindRestaurant(string[] list1, string[] list2)
    {
        var dict = new Dictionary<string, int>();
        var bestRating = int.MaxValue;

        for (int i = 0; i < list1.Length; i++)
        {
            dict.Add(list1[i], i + 1);
        }

        for (int i = 0; i < list2.Length; i++)
        {
            if (dict.ContainsKey(list2[i]))
            {
                var rating = i + dict[list2[i]] + 1000;
                dict[list2[i]] = rating;
                bestRating = Math.Min(bestRating, rating);
            }
        }

        var result = new List<string>();

        foreach (var pair in dict)
        {
            if (pair.Value == bestRating) result.Add(pair.Key);
        }

        return result.ToArray();
    }


    public bool CanConstruct(string ransomNote, string magazine)
    {
        Span<int> span = stackalloc int[26];

        foreach (var c in magazine) span[c - 'a']++;

        foreach (var c in ransomNote)
        {
            if (span[c - 'a'] == 0) return false;
            else span[c - 'a']--;
        }

        return true;
    }

    public string Tree2str(TreeNode root)
    {
        if (root == null) return string.Empty;

        var sb = new StringBuilder();
        sb.Append(root.val);

        if (root.left != null) Tree2strDFS(root.left, sb);
        else if (root.left == null && root.right != null) sb.Append("()");

        if (root.right != null) Tree2strDFS(root.right, sb);

        return sb.ToString();
    }

    private void Tree2strDFS(TreeNode node, StringBuilder sb)
    {
        sb.Append('(');
        sb.Append(node.val);

        if (node.left != null) Tree2strDFS(node.left, sb);
        else if (node.left == null && node.right != null) sb.Append("()");

        if (node.right != null) Tree2strDFS(node.right, sb);

        sb.Append(')');
    }

    public int FindDuplicate(int[] nums)
    {
        var numbers = new int[100001];

        foreach (int n in nums)
        {
            if (numbers[n] > 0) return n;
            else numbers[n]++;
        }

        return -1;
    }

    public ListNode ReverseBetween(ListNode head, int left, int right)
    {
        if (left == right) return head;

        var headPointer = head;

        ListNode start = null;
        ListNode leftPointer = null;

        var count = 1;

        while (count <= right)
        {
            if (count == left)
                leftPointer = headPointer;

            if (leftPointer == null)
                start = headPointer;

            headPointer = headPointer.next;
            count++;
        }

        count = right - left;

        ListNode prev = headPointer;

        while (count >= 0)
        {
            var next = leftPointer.next;
            leftPointer.next = prev;
            prev = leftPointer;
            leftPointer = next;

            count--;
        }

        if (start == null) return prev;

        start.next = prev;
        return head;
    }

    public void Flatten(TreeNode root)
    {
        if (root == null) return;

        var rootPointer = root;
        var stack = new Stack<TreeNode>();
        FlattenDFS(root.right, stack);
        FlattenDFS(root.left, stack);

        root.left = null;

        while (stack.Count > 0)
        {
            rootPointer.left = null;
            rootPointer.right = stack.Pop();
            rootPointer = rootPointer.right;
        }
    }

    public void FlattenDFS(TreeNode node, Stack<TreeNode> stack)
    {
        if (node == null) return;

        FlattenDFS(node.right, stack);
        FlattenDFS(node.left, stack);
        stack.Push(node);
    }

    public int GetDecimalValue(ListNode head)
    {
        var sb = new StringBuilder();

        var headPointer = head;

        while (headPointer != null)
        {
            sb.Append(headPointer.val);
            headPointer = headPointer.next;
        }

        if (sb.Length == 0) return 0;

        return Convert.ToInt32(sb.ToString(), 2);
    }



    public int[] LeftRightDifference(int[] nums)
    {
        var result = new int[nums.Length];
        var left = new int[nums.Length];
        var right = new int[nums.Length];

        for (int i = 1; i < nums.Length; i++)
        {
            left[i] = nums[i - 1] + left[i - 1];
        }

        for (int i = nums.Length - 2; i >= 0; i--)
        {
            right[i] = nums[i + 1] + right[i + 1];
        }

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = Math.Abs(left[i] - right[i]);
        }

        return result;
    }

    public ListNode Partition(ListNode head, int x)
    {
        var left = new ListNode();
        var right = new ListNode();

        var headPointer = head;
        var leftPointer = left;
        var rightPointer = right;

        while (headPointer != null)
        {
            if (headPointer.val < x)
            {
                leftPointer.next = headPointer;
                leftPointer = leftPointer.next;
            }
            else
            {
                rightPointer.next = headPointer;
                rightPointer = rightPointer.next;
            }

            headPointer = headPointer.next;
        }

        rightPointer.next = null;
        leftPointer.next = right.next;

        return left.next;
    }

    public IList<IList<int>> FindDifference(int[] nums1, int[] nums2)
    {
        var set1 = new HashSet<int>(nums1);
        var set2 = new HashSet<int>(nums2);

        var list1 = new List<int>();
        var list2 = new List<int>();

        foreach (var n in set1)
        {
            if (!set2.Contains(n)) list1.Add(n);
        }

        foreach (var n in set2)
        {
            if (!set1.Contains(n)) list2.Add(n);
        }

        return [list1, list2];
    }

    public ListNode DeleteDuplicates1(ListNode head)
    {
        ListNode headPointer = head;
        ListNode result = new ListNode();
        ListNode resultPointer = result;

        while (headPointer != null)
        {
            int value = headPointer.val;

            if (headPointer.next?.val == value)
            {
                while (headPointer?.val == value && headPointer != null)
                {
                    headPointer = headPointer.next;
                }
            }
            else
            {
                resultPointer.next = headPointer;
                resultPointer = resultPointer.next;
                headPointer = headPointer.next;
            }
        }

        resultPointer.next = null;

        return result.next;
    }

    public ListNode DeleteMiddle(ListNode head)
    {
        ListNode headPointer = head;

        ListNode slow = headPointer;
        ListNode fast = headPointer.next;

        ListNode prev = null;

        while (fast != null)
        {
            prev = slow;

            slow = slow.next;
            fast = fast.next?.next;
        }

        if (prev == null) return null;

        prev.next = slow.next;

        return head;
    }

    public bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        var count = n;

        for (int i = 0; i < flowerbed.Length; i++)
        {
            if (flowerbed[i] == 1) continue;
            if (i > 0 && flowerbed[i - 1] == 1) continue;
            if (i < flowerbed.Length - 1 && flowerbed[i + 1] == 1) continue;
            flowerbed[i] = 1;
            count--;
        }

        return count <= 0;
    }

    public double FindMaxAverage(int[] nums, int k)
    {
        var left = 0;
        var right = k - 1;

        var currentSum = 0;
        for (int i = left; i <= right; i++)
        {
            currentSum += nums[i];
        }

        double result = currentSum * 1.0 / k;
        while (right < nums.Length - 1)
        {
            currentSum -= nums[left];
            left++;
            right++;
            currentSum += nums[right];

            var temp = currentSum * 1.0 / k;

            if (temp > result) result = temp;
        }

        return result;
    }

    public int CountNegatives(int[][] grid)
    {
        var result = 0;

        var rows = grid.Length;
        var columns = grid[0].Length - 1;

        for (int row = 0; row < rows; row++)
        {
            var left = 0;
            var right = columns;

            if (grid[row][right] >= 0) continue;
            if (grid[row][left] < 0)
            {
                result += columns + 1;
                continue;
            }

            while (grid[row][left] >= 0)
            {
                var mid = left + (right - left) / 2;

                if (grid[row][mid] < 0) right = mid;
                else left = mid + 1;
            }

            result += columns - left + 1;
        }

        return result;
    }

    public int MinimumCost(int[] cost)
    {
        var result = 0;
        var count = 3;

        Array.Sort(cost);

        for (int i = cost.Length - 1; i >= 0; i--)
        {
            if (count == 1)
            {
                count = 3;
            }
            else
            {
                result += cost[i];
                count--;
            }
        }

        return result;
    }

    public int[] NumberOfLines(int[] widths, string s)
    {
        var lineCount = 1;
        var length = 0;

        for (int i = 0; i < s.Length; i++)
        {
            var value = widths[s[i] - 'a'];

            if (length + value > 100)
            {
                lineCount++;
                length = 0;
            }

            length += value;
        }

        return [lineCount, length];
    }

    public string Multiply(string num1, string num2)
    {
        return $"{BigInteger.Parse(num1) * BigInteger.Parse(num2)}";
    }

    public int MinElement(int[] nums)
    {
        var minNum = int.MaxValue;

        foreach (var num in nums)
        {
            var n = num;
            var temp = 0;

            while (n > 0)
            {
                temp += n % 10;
                n /= 10;
            }

            if (temp < minNum)
                minNum = temp;
        }

        return minNum;
    }

    public int GetMinimumDifference(TreeNode root)
    {
        if (root == null) return 0;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        var numbers = new List<int>();

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            numbers.Add(node.val);

            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        var result = int.MaxValue;

        for (int i = 0; i < numbers.Count; i++)
        {
            for (int j = 0; j < numbers.Count; j++)
            {
                if (i == j) continue;
                result = Math.Min(Math.Abs(numbers[i] - numbers[j]), result);
            }
        }

        return result;
    }


    private readonly HashSet<char> vowels = ['a', 'e', 'i', 'o', 'u'];

    public string ReverseVowels(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        var charArray = s.ToCharArray();

        while (left < right)
        {
            var leftLetter = char.ToLower(charArray[left]);
            var rightLetter = char.ToLower(charArray[right]);

            if (vowels.Contains(leftLetter) && vowels.Contains(rightLetter))
            {
                (charArray[left], charArray[right]) = (charArray[right], charArray[left]);
                left++;
                right--;
            }
            else if (vowels.Contains(leftLetter))
            {
                right--;
            }
            else if (vowels.Contains(rightLetter))
            {
                left++;
            }
            else
            {
                left++;
                right--;
            }
        }

        return new string(charArray);
    }

    public int NumberOfSpecialChars1(string word)
    {
        var lowers = new bool[26];
        var uppers = new bool[26];

        foreach (var letter in word)
        {
            if (char.IsLower(letter) && !lowers[letter - 'a'])
                lowers[letter - 'a'] = true;

            if (char.IsUpper(letter) && !uppers[letter - 'A'])
                uppers[letter - 'A'] = true;
        }

        var result = 0;

        for (int i = 0; i < 26; i++)
        {
            if (lowers[i] && uppers[i])
                result++;
        }

        return result;
    }

    public string ReverseStr(string s, int k)
    {
        if (k <= 1) return s;

        var charArray = s.ToCharArray();

        var left = 0;
        var right = Math.Min(k, s.Length) - 1;

        while (right < s.Length)
        {
            var lastIndex = right;

            while (left < right)
            {
                (charArray[right], charArray[left]) = (charArray[left], charArray[right]);
                left++;
                right--;
            }

            left = Math.Min(lastIndex + k + 1, s.Length - 1);
            right = Math.Min(left + k - 1, s.Length - 1);

            if (lastIndex + 1 == s.Length) break;
        }

        return new string(charArray);
    }

    public string ReverseWords(string s)
    {
        var sb = new StringBuilder();

        var fast = s.Length - 1;

        while (s[fast] == ' ' && fast >= 0) fast--;
        var slow = fast;

        while (fast >= 0)
        {
            if (s[fast] == ' ')
            {
                while (fast >= 0)
                {
                    if (fast < 0 || (fast > 0 && s[fast - 1] != ' '))
                    {
                        sb.Append(' ');
                        fast--;
                        slow = fast;
                        break;
                    }

                    fast--;
                }
            }
            else
            {
                while (fast >= 0)
                {
                    if (fast <= 0 || (fast > 0 && s[fast - 1] == ' '))
                    {
                        var lastIndex = fast - 1;

                        while (fast <= slow)
                        {
                            sb.Append(s[fast]);
                            fast++;
                        }

                        fast = lastIndex;
                        slow = lastIndex;

                        break;
                    }

                    fast--;
                }
            }
        }

        return sb.ToString();
    }

    public bool Check(int[] nums)
    {
        var canSkip = nums[0] >= nums[nums.Length - 1];

        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] > nums[i + 1] && canSkip)
            {
                canSkip = false;
                continue;
            }

            if (nums[i] <= nums[i + 1]) continue;
            return false;
        }

        return true;
    }

    public int ScoreOfString(string s)
    {
        var result = 0;

        for (int i = 0; i < s.Length - 1; i++)
        {
            result += Math.Abs(s[i] - s[i + 1]);
        }

        return result;
    }

    public string LicenseKeyFormatting(string s, int k)
    {
        var sb = new StringBuilder();
        var index = s.Length - 1;
        var count = k;

        while (index >= 0)
        {
            if (s[index] == '-')
            {
                index--;
                continue;
            }

            if (count == 0)
            {
                sb.Append('-');
                count = k;
                continue;
            }

            sb.Append(char.ToUpper(s[index]));
            index--;
            count--;
        }

        for (int i = 0; i < sb.Length / 2; i++)
        {
            (sb[i], sb[sb.Length - i - 1]) = (sb[sb.Length - i - 1], sb[i]);
        }

        return sb.ToString();
    }

    //[
    //[1,2,3,4],
    //[5,0,7,8],
    //[0,10,11,12],
    //[13,14,15,0]]

    //[
    //[0,1,2,0],
    //[3,4,5,2],
    //[1,3,1,5]
    //]
    public void SetZeroes(int[][] matrix)
    {
        var queue = new Queue<(int row, int column)>();
        var visited = new bool[matrix.Length, matrix[0].Length];

        for (int row = 0; row < matrix.Length; row++)
        {
            for (int column = 0; column < matrix[row].Length; column++)
            {
                if (matrix[row][column] != 0 || visited[row, column]) continue;

                SetZeroesDFS(matrix, row, column, (1, 0), visited);
                SetZeroesDFS(matrix, row, column, (-1, 0), visited);
                SetZeroesDFS(matrix, row, column, (0, 1), visited);
                SetZeroesDFS(matrix, row, column, (0, -1), visited);
            }
        }
    }

    private void SetZeroesDFS(int[][] matrix, int row, int column, (int rowShift, int columnShift) direction, bool[,] visited)
    {
        var shiftedRow = row + direction.rowShift;
        var shiftedColumn = column + direction.columnShift;

        if (shiftedRow < 0 ||
            shiftedColumn < 0 ||
            shiftedRow >= matrix.Length ||
            shiftedColumn >= matrix[shiftedRow].Length)
            return;

        if (matrix[shiftedRow][shiftedColumn] != 0)
        {
            matrix[shiftedRow][shiftedColumn] = 0;
            visited[shiftedRow, shiftedColumn] = true;
        }

        SetZeroesDFS(matrix, shiftedRow, shiftedColumn, direction, visited);
    }

    public int[] FindThePrefixCommonArray(int[] A, int[] B)
    {
        var arr = new int[A.Length + 1];
        var result = new int[A.Length];

        var count = 0;

        for (int i = 0; i < A.Length; i++)
        {
            arr[A[i]]++;
            if (arr[A[i]] == 2) count++;

            arr[B[i]]++;
            if (arr[B[i]] == 2) count++;

            result[i] = count;
        }

        return result;
    }

    public int GetCommon(int[] nums1, int[] nums2)
    {
        var left = 0;
        var right = 0;

        while (left < nums1.Length && right < nums2.Length)
        {
            if (nums1[left] == nums2[right]) return nums1[left];
            else if (nums1[left] < nums2[right]) left++;
            else right++;
        }

        return -1;
    }

    public IList<int> SpiralOrder(int[][] matrix)
    {
        var result = new int[matrix.Length * matrix[0].Length];
        var index = 0;

        var top = 0;
        var left = 0;

        var bottom = matrix.Length - 1;
        var right = matrix[0].Length - 1;

        while (top <= bottom && left <= right)
        {
            for (int i = left; i <= right; i++)
            {
                result[index++] = matrix[top][i];
            }

            top++;

            for (int i = top; i <= bottom; i++)
            {
                result[index++] = matrix[i][right];
            }

            right--;

            if (top <= bottom)
            {
                for (int i = right; i >= left; i--)
                {
                    result[index++] = matrix[bottom][i];
                }

                bottom--;
            }

            if (left <= right)
            {
                for (int i = bottom; i >= top; i--)
                {
                    result[index++] = matrix[i][left];
                }

                left++;
            }
        }

        return result;
    }

    public int FindMin(int[] nums)
    {
        int left = 0;
        int right = nums.Length - 1;

        while (left < right)
        {
            if (nums[left] < nums[right]) return nums[left];

            int mid = left + (right - left) / 2;

            if (nums[mid] > nums[right]) left = mid + 1;
            else if (nums[mid] < nums[left]) right = mid;
            else
            {
                var min = nums[mid];

                while (left < right)
                {
                    min = Math.Min(min, Math.Min(nums[left++], nums[right--]));
                }

                return min;
            }
        }

        return nums[left];
    }

    public int MyAtoi(string s)
    {
        if (s.Length == 0) return 0;
        var result = 0;

        bool isNegative = false;
        int index = 0;

        while (index < s.Length)
        {

            if (char.IsWhiteSpace(s[index]))
            {
                index++;
                continue;
            }

            if (s[index] == '-')
            {
                isNegative = true;
                index++;
                break;
            }

            if (s[index] == '+')
            {
                index++;
                break;
            }

            if (s[index] != ' ' || s[index] != '-' || s[index] != '+') break;
        }

        while (index < s.Length)
        {
            if (!char.IsDigit(s[index])) break;

            var value = s[index] - '0';

            if (result > (int.MaxValue - value) / 10)
            {
                return !isNegative ? int.MaxValue : int.MinValue;
            }

            result = result * 10 + value;

            index++;
        }

        return !isNegative ? result : -result;
    }

    public void DeleteNode(ListNode node)
    {
        node.val = node.next.val;
        node.next = node.next.next;
    }

    public int[] SortArrayByParity(int[] nums)
    {
        var left = 0;
        var right = nums.Length - 1;

        while (left < right)
        {
            if (nums[left] % 2 != 0)
            {
                var temp = nums[left];
                nums[left] = nums[right];
                nums[right] = temp;
                right--;
            }
            else
            {
                left++;
            }
        }

        return nums;
    }

    public int CountSegments(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;

        var result = 0;
        var index = 0;

        while (index < s.Length)
        {
            if (s[index] != ' ')
            {
                result++;
            }

            while (index < s.Length && s[index] != ' ')
            {
                index++;
            }

            while (index < s.Length && s[index] == ' ')
            {
                index++;
            }
        }

        return result;
    }

    public string Convert1(string s, int numRows)
    {
        if (numRows == 1) return s;

        var lines = new List<char>[numRows];
        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] = [];
        }

        var desc = false;
        var index = 0;

        foreach (var c in s)
        {
            lines[index].Add(c);

            if (desc)
            {
                index--;
                if (index < 0)
                {
                    desc = false;
                    index = 1;
                }
            }
            else
            {
                index++;
                if (index >= numRows)
                {
                    desc = true;
                    index = numRows - 2;
                }
            }
        }

        var sb = new StringBuilder();

        foreach (var line in lines)
        {
            sb.Append(string.Join("", line));
        }

        return sb.ToString();
    }

    public ListNode ReverseKGroup(ListNode head, int k)
    {
        if (k <= 0) return head;

        ListNode headPointer = head;
        ListNode result = new();
        ListNode resultPointer = result;

        while (headPointer != null)
        {
            var temp = headPointer;
            var count = 0;

            while (temp != null && count != k)
            {
                count++;
                temp = temp.next;
            }

            if (count < k)
            {
                resultPointer.next = headPointer;
                return result.next;
            }

            ListNode current = headPointer;
            ListNode prev = null;

            for (int i = 0; i < k; i++)
            {
                var next = current.next;
                current.next = prev;
                prev = current;
                current = next;
            }

            resultPointer.next = prev;

            while (resultPointer.next != null)
            {
                resultPointer = resultPointer.next;
            }

            headPointer = current;
        }

        return result.next;
    }

    public int AddDigits(int num)
    {
        var result = num;

        while (result >= 10)
        {
            var temp = result;
            var number = 0;

            while (temp > 0)
            {
                number += temp % 10;
                temp /= 10;
            }

            result = number;
        }

        return result;
    }

    public int[] SeparateDigits(int[] nums)
    {
        var list = new List<int>();

        foreach (int n in nums)
        {
            var temp = n;
            var tempList = new List<int>();

            while (temp > 0)
            {
                tempList.Add(temp % 10);
                temp = temp / 10;
            }


            for (int i = tempList.Count - 1; i >= 0; i--)
            {
                list.Add(tempList[i]);
            }

        }

        return [.. list];
    }


    // Input: grid = [[1,2,3,4],[5,6,7,8],[9,10,11,12],[13,14,15,16]], k = 2
    // Output: [[3, 4, 8, 12],[2, 11, 10, 16],[1, 7, 6, 15],[5, 9, 13, 14]]

    //[
    //[10,  1,  4,  8],
    //[6,   6,  3,  10],
    //[7,   4,  7,  10],
    //[1,   10, 6,  1],
    //[2,   1,  1,  10],
    //[3,   8,  9,  2],
    //[7,   1,  10, 10],
    //[7,   1,  4,  9],
    //[2,   2,  4,  2],
    //[10,  7,  5,  10]
    //]

    //[
    //[1,4,8,10],
    //[10,3,7,10],
    //[6,6,6,1],
    //[7,4,1,10],
    //[1,10,9,2],
    //[2,1,10,10],
    //[3,8,4,9],
    //[7,1,4,2],
    //[7,2,2,10],
    //[2,10,7,5]]

    //[
    //[1,4,8,10],
    //[10,3,7,10],
    //[6,6,6,1],
    //[7,4,1,10],
    //[1,10,9,2],
    //[2,1,10,10],
    //[3,8,4,9],
    //[7,1,4,2],
    //[7,1,2,10],
    //[2,10,7,5]]
    public int[][] RotateGrid(int[][] grid, int k)
    {
        var rows = grid.Length;
        var columns = grid[0].Length;
        var startRow = 0;
        var startColumn = 0;

        while (rows > 1 && columns > 1)
        {
            var count = k % (rows * 2 + columns * 2 - 2);
            for (int time = 0; time < count; time++)
            {
                var temp = grid[startRow][startColumn];

                for (int i = 0; i < columns - 1; i++)
                {
                    grid[startRow][i + startColumn] = grid[startRow][i + startColumn + 1];
                }

                for (int i = 0; i < rows - 1; i++)
                {
                    grid[i + startRow][startColumn + columns - 1] = grid[i + startRow + 1][startColumn + columns - 1];
                }

                for (int i = startColumn + columns - 1; i > startColumn; i--)
                {
                    grid[startRow + rows - 1][i] = grid[startRow + rows - 1][i - 1];
                }

                for (int i = startRow + rows - 1; i > startRow + 1; i--)
                {
                    grid[i][startColumn] = grid[i - 1][startColumn];
                }

                grid[startRow + 1][startColumn] = temp;
            }

            rows -= 2;
            columns -= 2;
            startRow++;
            startColumn++;
        }

        return grid;
    }

    public int RemoveElement(int[] nums, int val)
    {
        var left = 0;
        var right = nums.Length - 1;
        var result = 0;

        while (left <= right)
        {
            if (nums[left] != val)
            {
                result++;
                left++;
            }
            else
            {
                var temp = nums[right];
                nums[right] = nums[left];
                nums[left] = temp;
                right--;
            }
        }

        return result;
    }

    public int KthSmallest(TreeNode root, int k)
    {
        if (root == null || k <= 0) return 0;

        var queue = new Queue<TreeNode>();
        var priorityQueue = new PriorityQueue<int, int>();

        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            priorityQueue.Enqueue(node.val, node.val);

            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        var result = 0;

        for (int i = 0; i < k && priorityQueue.Count != 0; i++)
        {
            result = priorityQueue.Dequeue();
        }

        return result;
    }

    public char[][] RotateTheBox(char[][] boxGrid)
    {
        var result = new char[boxGrid[0].Length][];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = new char[boxGrid.Length];
        }

        for (int i = 0; i < boxGrid[0].Length; i++)
        {
            for (int j = boxGrid.Length - 1; j >= 0; j--)
            {
                result[i][j] = boxGrid[Math.Abs(boxGrid.Length - 1 - j)][i];
            }
        }

        for (int i = result.Length - 1; i >= 0; i--)
        {
            for (int j = 0; j < result[i].Length; j++)
            {
                if (result[i][j] == '.')
                {
                    int row = i - 1;

                    while (row >= 0)
                    {
                        if (result[row][j] == '*') break;

                        if (result[row][j] == '#')
                        {
                            result[row][j] = '.';
                            result[i][j] = '#';
                            break;
                        }
                        row--;
                    }
                }
            }
        }

        return result;
    }


    public ListNode RotateRight(ListNode head, int k)
    {
        if (head?.next == null) return head;

        var steps = 0;

        var headPointer = head;

        while (headPointer != null)
        {
            steps++;
            headPointer = headPointer.next;
        }

        k = k % steps;

        var leftPointer = head;
        var rightPointer = head;

        for (int i = 0; i < k; i++)
        {
            while (rightPointer != null)
            {
                if (rightPointer.next?.next == null)
                {
                    rightPointer.next?.next = leftPointer;
                    leftPointer = rightPointer.next;
                    rightPointer.next = null;

                    rightPointer = leftPointer;
                    break;
                }

                rightPointer = rightPointer.next;
            }
        }

        return leftPointer;
    }

    public void Rotate(int[][] matrix)
    {
        var length = matrix.Length;
        var squareCount = length / 2;

        for (int i = 0; i < squareCount; i++)
        {
            for (int j = i; j < length - i - 1; j++)
            {
                var temp = matrix[i][j];
                matrix[i][j] = matrix[length - j - 1][i];
                matrix[length - j - 1][i] = matrix[length - i - 1][length - j - 1];
                matrix[length - i - 1][length - j - 1] = matrix[j][length - i - 1];
                matrix[j][length - i - 1] = temp;
            }
        }
    }

    public int Reverse(int x)
    {
        long n = x;
        long result = 0L;

        if (x < 0) n *= -1;

        while (n > 0)
        {
            result *= 10;
            result += n % 10;

            if (result > int.MaxValue || result < int.MinValue)
                return 0;

            n /= 10;
        }

        return x >= 0 ? (int)result : (int)-result;
    }

    //  Input: nums = [4,3,2,6]
    //  Output: 26
    //  Explanation:
    //  F(0) = (0 * 4) + (1 * 3) + (2 * 2) + (3 * 6) = 0 + 3 + 4 + 18 = 25
    //  F(1) = (0 * 6) + (1 * 4) + (2 * 3) + (3 * 2) = 0 + 4 + 6 + 6 = 16
    //  F(2) = (0 * 2) + (1 * 6) + (2 * 4) + (3 * 3) = 0 + 6 + 8 + 9 = 23
    //  F(3) = (0 * 3) + (1 * 2) + (2 * 6) + (3 * 4) = 0 + 2 + 12 + 12 = 26
    //  So the maximum value of F(0), F(1), F(2), F(3) is F(3) = 26.
    public int MaxRotateFunction(int[] nums)
    {
        var result = 0;
        var dp = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++)
        {
            var n = nums[i] * i;
            dp[0] = dp[0] + n;

            var dpIndex = 1;

            for (int j = 0; j < nums.Length - 1; j++)
            {
                var index = nums.Length - 1 - i;
                n = nums[index] * i;
                dp[dpIndex] = dp[index] + n;
                dpIndex++;
            }
        }

        for (int i = 0; i < dp.Length; i++)
        {
            result = Math.Max(result, dp[i]);
        }

        return result;
    }

    public double MyPow(double x, int n)
    {
        long degree = n;

        if (degree < 0)
        {
            x = 1 / x;
            degree = -degree;
        }

        return MyPowRecursion(x, degree);
    }

    private double MyPowRecursion(double x, long n)
    {
        if (n == 0) return 1.0;

        double half = MyPowRecursion(x, n / 2);

        if (n % 2 == 0)
        {
            return half * half;
        }
        else
        {
            return half * half * x;
        }
    }

    public int MaxPathScore(int[][] grid, int k)
    {
        Span<(int cost, int value, int rate)> dp = stackalloc (int cost, int score, int rate)[grid[0].Length];

        for (int i = 0; i < grid[0].Length; i++)
        {
            var value = grid[0][i];
            var cost = grid[0][i] > 0 ? 1 : 0;
            dp[i] = (cost, value, value - cost);
        }

        for (int i = 1; i < grid.Length; i++)
        {
            var value = grid[i][0];
            var cost = value > 0 ? 1 : 0;

            dp[0] = (dp[0].cost + cost, dp[0].value + value, dp[0].rate = dp[0].rate + value - cost);

            for (int j = 1; j < grid[i].Length; j++)
            {
                value = grid[i][j];
                cost = value > 0 ? 1 : 0;

                if (dp[j].rate <= dp[j - 1].rate)
                    dp[j] = (dp[j - 1].cost + cost, dp[j - 1].value + value, dp[j - 1].rate = dp[j - 1].rate + value - cost);
                else
                    dp[j] = (dp[j].cost + cost, dp[j].value + value, dp[j].rate = dp[j].rate + value - cost);
            }
        }

        return dp[^1].cost > k ? -1 : dp[^1].value;
    }

    public ListNode SwapPairs(ListNode head)
    {
        var node = head;

        while (node?.next != null)
        {
            var temp = node.val;
            node.val = node.next.val;
            node.next.val = temp;

            node = node.next;
        }

        return head;
    }

    public int MinOperations(int[][] grid, int x)
    {
        var array = new int[grid.Length * grid[0].Length];

        var index = 0;

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                array[index++] = grid[i][j];
            }
        }

        Array.Sort(array);

        var targetNumber = array[array.Length / 2];

        var result = 0;

        for (int i = 0; i < array.Length; i++)
        {
            var temp = array[i];
            var shouldBeLess = temp > targetNumber;

            while (temp != targetNumber)
            {
                if (shouldBeLess && temp < targetNumber) return -1;
                if (!shouldBeLess && temp > targetNumber) return -1;

                if (shouldBeLess) temp -= x;
                else temp += x;

                result++;
            }
        }

        return result;
    }

    enum DirectionFrom
    {
        Up = 1,
        Down = 2,
        Left = 3,
        Right = 4
    }

    private IDictionary<int, IDictionary<DirectionFrom, HashSet<int>>> roads =
        new Dictionary<int, IDictionary<DirectionFrom, HashSet<int>>>()
    {
        { 1, new Dictionary<DirectionFrom, HashSet<int>>()
            {
                { DirectionFrom.Left, [1, 4, 6] },
                { DirectionFrom.Right, [1, 3, 5] },
            }
        },
        { 2, new Dictionary<DirectionFrom, HashSet<int>>()
            {
                { DirectionFrom.Up, [2, 3, 4] },
                { DirectionFrom.Down, [2, 5, 6] },
            }
        },
        { 3, new Dictionary<DirectionFrom, HashSet<int>>()
            {
                { DirectionFrom.Left, [1, 4, 6] },
                { DirectionFrom.Down, [2, 5, 6] },
            }
        },
        { 4, new Dictionary<DirectionFrom, HashSet<int>>()
            {
                { DirectionFrom.Down, [2, 5, 6] },
                { DirectionFrom.Right, [1, 3, 5] },
            }
        },
        { 5, new Dictionary<DirectionFrom, HashSet<int>>()
            {
                { DirectionFrom.Left, [1, 4, 6] },
                { DirectionFrom.Up, [2, 3, 4] },
            }
        },
        { 6, new Dictionary<DirectionFrom, HashSet<int>>()
            {
                { DirectionFrom.Up, [2, 3, 4] },
                { DirectionFrom.Right, [1, 3, 5] },
            }
        },

    };

    public bool HasValidPath(int[][] grid)
    {
        var queue = new Queue<(int row, int column)>();
        var visited = new bool[grid.Length, grid[0].Length];

        queue.Enqueue((0, 0));
        visited[0, 0] = true;

        var directions = new (int rowShift, int columnShift)[] { (1, 0), (-1, 0), (0, 1), (0, -1) };

        while (queue.Count > 0)
        {
            var (row, column) = queue.Dequeue();

            if (row == grid.Length - 1 && column == grid[row].Length - 1)
                return true;

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = rowShift + row;
                var shiftedColumn = columnShift + column;

                if (shiftedRow < 0 ||
                    shiftedColumn < 0 ||
                    shiftedRow >= grid.Length ||
                    shiftedColumn >= grid[shiftedRow].Length ||
                    visited[shiftedRow, shiftedColumn])
                    continue;

                var directionForm = DirectionFrom.Up;

                if (rowShift == -1) directionForm = DirectionFrom.Down;
                else if (columnShift == -1) directionForm = DirectionFrom.Right;
                else if (columnShift == 1) directionForm = DirectionFrom.Left;

                if (!roads[grid[shiftedRow][shiftedColumn]].ContainsKey(directionForm))
                    continue;

                if (!roads[grid[shiftedRow][shiftedColumn]][directionForm].Contains(grid[row][column]))
                    continue;

                queue.Enqueue((shiftedRow, shiftedColumn));
                visited[shiftedRow, shiftedColumn] = true;
            }
        }

        return false;
    }

    public bool IsPowerOfTwo(int n)
    {
        if (n == 1) return true;
        if (n <= 0 || n % 2 != 0) return false;
        return IsPowerOfTwo(n / 2);
    }

    public ListNode RemoveElements(ListNode head, int val)
    {
        ListNode root = head;
        ListNode result = new ListNode();
        ListNode resultHead = result;

        while (root != null)
        {
            if (root.val != val)
            {
                resultHead.next = new(root.val);
                resultHead = resultHead.next;
            }

            root = root.next;
        }

        return result.next;
    }

    public int FurthestDistanceFromOrigin(string moves)
    {
        var result = 0;
        var emptyMoves = 0;

        for (int i = 0; i < moves.Length; i++)
        {
            if (moves[i] == 'L') result--;
            else if (moves[i] == 'R') result++;
            else emptyMoves++;
        }

        return Math.Abs(result) + emptyMoves;
    }

    public int LengthOfLIS1(int[] nums)
    {
        if (nums.Length < 2) return nums.Length;

        var result = 1;

        Span<int> dp = stackalloc int[nums.Length + 1];
        dp[0] = 1;

        for (int i = 1; i < nums.Length; i++)
        {
            dp[i] = 1;

            for (int j = 0; j < i; j++)
            {
                if (nums[i] > nums[j])
                {
                    dp[i] = Math.Max(dp[i], dp[j] + 1);
                    result = Math.Max(result, dp[i]);
                }
            }
        }

        return result;
    }

    public int NumDistinct(string s, string t)
    {
        var dp = new int[s.Length + 1][];

        for (int i = 0; i < dp.Length; i++)
        {
            dp[i] = new int[t.Length + 1];
        }

        for (int i = 0; i <= s.Length; i++)
        {
            dp[i][0] = 1;
        }

        for (int i = 1; i < dp.Length; i++)
        {
            for (int j = 1; j < dp[i].Length; j++)
            {
                if (s[i - 1] == t[j - 1])
                    dp[i][j] = dp[i - 1][j - 1] + dp[i - 1][j];
                else
                    dp[i][j] = dp[i - 1][j];
            }
        }

        return dp[s.Length][t.Length];
    }

    public int MinimumDeleteSum(string s1, string s2)
    {
        var dp = new int[s1.Length + 1, s2.Length + 1];

        for (int i = 1; i <= s1.Length; i++)
        {
            dp[i, 0] = dp[i - 1, 0] + s1[i - 1];
        }

        for (int i = 1; i <= s2.Length; i++)
        {
            dp[0, i] = dp[0, i - 1] + s2[i - 1];
        }

        for (int i = 1; i < dp.GetLength(0); i++)
        {
            for (int j = 1; j < dp.GetLength(1); j++)
            {
                if (s1[i - 1] == s2[j - 1]) dp[i, j] = dp[i - 1, j - 1];
                else dp[i, j] = Math.Min(dp[i - 1, j] + s1[i - 1], dp[i, j - 1] + s2[j - 1]);
            }
        }

        return dp[s1.Length, s2.Length];
    }

    public int MinDistance(string word1, string word2)
    {
        var dp = new int[word1.Length + 1][];

        for (int i = 0; i <= word1.Length; i++)
        {
            dp[i] = new int[word2.Length + 1];
            dp[i][0] = i;
        }

        for (int i = 0; i <= word2.Length; i++)
        {
            dp[0][i] = i;
        }

        for (int i = 1; i < dp.Length; i++)
        {
            for (int j = 1; j < dp[i].Length; j++)
            {
                if (word1[i - 1] == word2[j - 1])
                    dp[i][j] = dp[i - 1][j - 1];
                else
                    dp[i][j] = Math.Min(Math.Min(dp[i - 1][j - 1], dp[i - 1][j]), dp[i][j - 1]) + 1;
            }
        }

        return dp[word1.Length][word2.Length];
    }

    public int LongestPalindromeSubseq(string s)
    {
        var length = s.Length;

        var dp = new int[length, length];

        for (int i = 0; i < length; i++)
        {
            dp[i, i] = 1;
        }

        for (int i = 0; i < length - 1; i++)
        {
            if (s[i] == s[i + 1])
            {
                dp[i, i + 1] = 2;
            }
            else dp[i, i + 1] = 1;
        }

        for (int len = 3; len <= length; len++)
        {
            for (int index = 0; index <= length - len; index++)
            {
                var secondIndex = index + len - 1;

                if (s[index] == s[secondIndex])
                    dp[index, secondIndex] = dp[index + 1, secondIndex - 1] + 2;

                else
                    dp[index, secondIndex] = Math.Max(dp[index + 1, secondIndex], dp[index, secondIndex - 1]);
            }
        }

        return dp[0, length - 1];
    }

    public int[] KWeakestRows(int[][] mat, int k)
    {
        var queue = new PriorityQueue<int, (double percent, int row)>();

        for (int row = 0; row < mat.Length; row++)
        {
            var soldiers = 0;

            for (int column = 0; column < mat[row].Length; column++)
            {
                if (mat[row][column] == 1) soldiers++;
            }

            queue.Enqueue(row, ((soldiers * 1.0 / mat[row].Length) * 100, row));
        }

        var result = new int[k];

        for (int i = 0; i < k && queue.Count > 0; i++)
        {
            result[i] = queue.Dequeue();
        }

        return result;
    }

    public ListNode MergeKLists(ListNode[] lists)
    {
        var queue = new PriorityQueue<int, int>();

        foreach (var list in lists)
        {
            var head = list;

            while (head != null)
            {
                queue.Enqueue(head.val, head.val);
                head = head.next;
            }
        }

        ListNode result = new ListNode();

        var headResult = result;

        while (queue.Count > 0)
        {
            headResult.next = new ListNode(queue.Dequeue());
            headResult = headResult.next;
        }

        return result.next;
    }

    public bool CanMakeArithmeticProgression(int[] arr)
    {
        if (arr.Length < 2) return true;
        Array.Sort(arr);

        var step = arr[1] - arr[0];

        for (int i = 1; i < arr.Length - 1; i++)
        {
            if (arr[i + 1] - arr[i] != step) return false;
        }

        return true;
    }

    public int MirrorDistance(int n)
    {
        var number = n;
        var reverseNumber = 0;

        while (number >= 10)
        {
            reverseNumber *= 10;
            reverseNumber += number % 10;
            number /= 10;
        }

        reverseNumber *= 10;
        reverseNumber += number;

        return Math.Abs(n - reverseNumber);
    }

    public bool WordBreak(string s, IList<string> wordDict)
    {
        var longestWordLength = 0;
        var wordSet = new HashSet<string>();

        foreach (var word in wordDict)
        {
            wordSet.Add(word);
            longestWordLength = Math.Max(longestWordLength, word.Length);
        }

        var length = s.Length + 1;
        var dp = new bool[length];
        dp[0] = true;

        for (int lengthOfSubstring = 0; lengthOfSubstring < length; lengthOfSubstring++)
        {
            for (int index = Math.Max(0, lengthOfSubstring - longestWordLength); index < lengthOfSubstring; index++)
            {
                var word = s[index..lengthOfSubstring];

                Console.WriteLine($"Ищем слово {word} в словаре..(j={index}, i={lengthOfSubstring}, dp[j]={dp[index]})");

                if (dp[index] && wordSet.Contains(word))
                {
                    Console.WriteLine("Нашли!");

                    dp[lengthOfSubstring] = true;
                    break;
                }

                Console.WriteLine("Слово не найдено...");
            }
        }

        return dp[length - 1];
    }

    public string LongestPalindrome1(string s)
    {
        var length = s.Length;
        if (length == 0) return string.Empty;

        var dp = new bool[length, length];

        var start = 0;
        var maxLength = 1;

        for (int i = 0; i < length; i++)
        {
            dp[i, i] = true;
        }

        for (int i = 0; i < length - 1; i++)
        {
            if (s[i] == s[i + 1])
            {
                dp[i, i + 1] = true;
                start = i;
                maxLength = 2;
            }
        }

        for (int i = 3; i <= length; i++)
        {
            for (int j = 0; j <= length - i; j++)
            {
                var k = j + i - 1;
                if (s[j] == s[k] && dp[j + 1, k - 1])
                {
                    dp[j, k] = true;
                    start = j;
                    maxLength = i;
                }
            }
        }

        return s.Substring(start, maxLength);
    }

    public int ClosestTarget(string[] words, string target, int startIndex)
    {
        if (words[startIndex] == target) return 0;

        var left = startIndex - 1;
        var right = startIndex + 1;

        var steps = 1;

        while (left != startIndex && right != startIndex)
        {
            if (left < 0) left = words.Length - 1;
            if (right > words.Length - 1) right = 0;

            if (words[left] == target || words[right] == target)
                return steps;

            right++;
            left--;

            steps++;
        }

        return -1;
    }

    public int MaximalSquare(char[][] matrix)
    {
        var result = 0;
        var numbers = new int[matrix.Length, matrix[0].Length];

        for (int row = 0; row < matrix.Length; row++)
        {
            for (int column = 0; column < matrix[row].Length; column++)
            {
                if (matrix[row][column] == '1')
                {
                    if (row > 0 && column > 0)
                    {
                        numbers[row, column] = Math.Min(
                            Math.Min(numbers[row - 1, column], numbers[row, column - 1]),
                            numbers[row - 1, column - 1]) + 1;

                        result = Math.Max(result, numbers[row, column]);
                        continue;
                    }
                    else
                    {
                        numbers[row, column] = 1;
                    }

                    result = Math.Max(result, numbers[row, column]);
                }
            }
        }

        return result * result;
    }

    public int[] PlusOne(int[] digits)
    {
        if (digits.Length == 0) return digits;

        var addExtra = true;

        for (int i = digits.Length - 1; i >= 0; i--)
        {
            var number = digits[i];
            if (addExtra) number += 1;
            addExtra = number >= 10;
            digits[i] = number % 10;
        }

        if (addExtra) return [1, .. digits];

        return digits;
    }

    public int MinFallingPathSum(int[][] matrix)
    {
        var length = matrix[0].Length;
        var prev = new int[length];
        var current = new int[length];

        for (int i = 0; i < matrix.Length; i++)
        {
            for (int j = 0; j < matrix[i].Length; j++)
            {
                var value = matrix[i][j] + prev[j];

                if (j > 0) value = Math.Min(value, matrix[i][j] + prev[j - 1]);
                if (j < matrix[i].Length - 1) value = Math.Min(value, matrix[i][j] + prev[j + 1]);

                current[j] = value;
            }

            prev = [.. current];
        }

        var result = int.MaxValue;

        foreach (var number in current)
        {
            result = Math.Min(result, number);
        }

        return result;
    }

    public int MinimumTotal(IList<IList<int>> triangle)
    {
        var dp = new int[triangle[^1].Count];

        for (int i = 0; i < triangle[^1].Count; i++)
        {
            dp[i] = triangle[^1][i];
        }

        for (int i = triangle.Count - 2; i >= 0; i--)
        {
            for (int j = 0; j < triangle[i].Count; j++)
            {
                dp[j] = Math.Min(dp[j], dp[j + 1]) + triangle[i][j];
            }
        }

        return dp[0];
    }

    public int UniquePathsWithObstacles(int[][] obstacleGrid)
    {
        if (obstacleGrid[^1][^1] == 1 || obstacleGrid[0][0] == 1) return 0;

        var line = new int[obstacleGrid[0].Length];

        for (int i = 0; i < line.Length; i++)
        {
            if (obstacleGrid[0][i] == 1) break;
            line[i] = 1;
        }

        if (obstacleGrid.Length == 1 || obstacleGrid[0].Length == 1) return line[^1];

        for (int row = 1; row < obstacleGrid.Length; row++)
        {
            if (obstacleGrid[row][0] == 1) line[0] = 0;
            for (int column = 1; column < obstacleGrid[row].Length; column++)
            {
                if (obstacleGrid[row][column] == 1)
                {
                    line[column] = 0;
                }
                else
                {
                    line[column] = line[column - 1] + line[column];
                }
            }
        }

        return line[^1];
    }

    public int MinPathSum(int[][] grid)
    {
        if (grid.Length == 1 || grid[0].Length == 1)
        {
            var result = 0;

            for (int row = 0; row < grid.Length; row++)
            {
                for (int column = 0; column < grid[row].Length; column++)
                {
                    result += grid[row][column];
                }
            }

            return result;
        }

        var line = new int[grid[0].Length];

        line[0] = grid[0][0];
        for (int i = 1; i < line.Length; i++)
        {
            line[i] = grid[0][i] + line[i - 1];
        }

        for (int row = 1; row < grid.Length; row++)
        {
            line[0] = line[0] + grid[row][0];
            for (int column = 1; column < grid[row].Length; column++)
            {
                line[column] = Math.Min(line[column - 1], line[column]) + grid[row][column];
            }
        }

        return line[^1];
    }

    public int UniquePaths(int m, int n)
    {
        if (m == 1 || n == 1) return 1;

        var line1 = new int[n];
        var line2 = new int[n];

        for (int i = 0; i < n; i++)
        {
            line1[i] = 1;
        }

        for (int i = 1; i <= m; i++)
        {
            for (int j = 1; j < n; j++)
            {
                line2[j] = line2[j] + line1[j - 1];
                line1[j] = line2[j];
            }
        }

        return line2[^1];
    }


    //Not solved
    public int DeleteAndEarn(int[] nums)
    {
        var dict = new SortedDictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (!dict.ContainsKey(nums[i])) dict.Add(nums[i], 0);
            dict[nums[i]] += nums[i];
        }

        var prev = dict.First().Key;
        var current = dict.ElementAt(1).Key;

        var max = 0;

        for (int i = 2; i < dict.Count; i++)
        {
            var currentKey = dict.ElementAt(i).Key;
            if (currentKey - 1 == current)
            {

            }
            else
            {
            }
        }

        return max;
    }

    public int Rob(int[] nums)
    {
        if (nums.Length == 0) return 0;
        if (nums.Length == 1) return nums[0];
        if (nums.Length == 2) return Math.Max(nums[0], nums[1]);

        var prev = nums[0];
        var current = Math.Max(nums[0], nums[1]);

        for (int i = 2; i < nums.Length; i++)
        {
            var next = Math.Max(prev + nums[i], current);
            prev = current;
            current = next;
        }

        return current;
    }

    public int MinCostClimbingStairs(int[] cost)
    {
        if (cost.Length == 0) return 0;
        if (cost.Length == 1) return cost[0];

        var prev = cost[0];
        var current = cost[1];

        for (int i = 2; i < cost.Length; i++)
        {
            var next = Math.Min(prev, current) + cost[i];
            prev = current;
            current = next;
        }

        return Math.Min(prev, current);
    }

    public int Tribonacci(int n)
    {
        if (n == 0) return 0;
        if (n < 3) return 1;

        var prevprev = 0;
        var prev = 1;
        var current = 1;

        for (int i = 3; i <= n; i++)
        {
            var next = prevprev + prev + current;
            prevprev = prev;
            prev = current;
            current = next;
        }

        return current;
    }

    public int ShortestPathAllKeys(string[] grid)
    {
        var keyCount = 0;
        var startedRow = 0;
        var startedColumn = 0;

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == '@')
                {
                    startedRow = i;
                    startedColumn = j;
                }

                if (char.IsLetter(grid[i][j]) && char.IsLower(grid[i][j])) keyCount++;
            }
        }

        if (keyCount == 0) return 0;

        int allKeysMask = (1 << keyCount) - 1;

        var queue = new Queue<(int row, int column, int keysMask, int length)>();
        queue.Enqueue((startedRow, startedColumn, 0, 0));

        var visited = new bool[grid.Length, grid[0].Length, 1 << keyCount];
        visited[startedRow, startedColumn, 0] = true;

        Span<(short rowShift, short columnShift)> directions = [(-1, 0), (0, -1), (1, 0), (0, 1)];

        while (queue.Count > 0)
        {
            var (row, column, keysMask, length) = queue.Dequeue();
            var keys = keysMask;

            if (char.IsLetter(grid[row][column]) && char.IsLower(grid[row][column]))
            {
                int bit = 1 << (grid[row][column] - 'a');
                if ((keys & bit) == 0)
                {
                    int newKeys = keys | bit;
                    visited[row, column, newKeys] = true;
                    queue.Enqueue((row, column, newKeys, length));

                    if (newKeys == allKeysMask)
                        return length;

                    keys = newKeys;
                }
            }

            if (char.IsLetter(grid[row][column]) &&
                char.IsUpper(grid[row][column]) &&
                (keys & (1 << (grid[row][column] - 'A'))) == 0)
                continue;

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = row + rowShift;
                var shiftedColumn = column + columnShift;

                if (shiftedRow < 0 ||
                    shiftedColumn < 0 ||
                    shiftedRow >= grid.Length ||
                    shiftedColumn >= grid[shiftedRow].Length ||
                    grid[shiftedRow][shiftedColumn] == '#' ||
                    visited[shiftedRow, shiftedColumn, keys])
                    continue;

                visited[shiftedRow, shiftedColumn, keys] = true;
                queue.Enqueue((shiftedRow, shiftedColumn, keys, length + 1));
            }
        }

        return -1;
    }


    public int OrangesRotting(int[][] grid)
    {
        int freshOranges = 0;
        var queue = new Queue<(int row, int column)>();

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == 1) freshOranges++;
                if (grid[i][j] == 2) queue.Enqueue((i, j));
            }
        }

        if (freshOranges == 0) return 0;

        Span<(short rowShift, short columnShift)> directions = [(-1, 0), (0, -1), (1, 0), (0, 1)];

        int minutes = 0;

        while (queue.Count > 0)
        {
            var size = queue.Count;

            for (int i = 0; i < size; i++)
            {
                var (row, column) = queue.Dequeue();

                foreach (var (rowShift, columnShift) in directions)
                {
                    var shiftedRow = row + rowShift;
                    var shiftedColumn = column + columnShift;

                    if (shiftedRow < 0 ||
                        shiftedRow >= grid.Length ||
                        shiftedColumn < 0 ||
                        shiftedColumn >= grid[shiftedRow].Length ||
                        grid[shiftedRow][shiftedColumn] != 1)
                        continue;

                    freshOranges--;
                    grid[shiftedRow][shiftedColumn] = 2;
                    queue.Enqueue((shiftedRow, shiftedColumn));
                }
            }

            minutes++;
        }

        return freshOranges == 0 ? minutes - 1 : -1;
    }

    public IList<IList<int>> CriticalConnections(int n, IList<IList<int>> connections)
    {
        var cct = new CriticalConnectionsTarjian(n, connections);
        var criticalConnections = cct.FindConnections();
        return criticalConnections;
    }

    private class CriticalConnectionsTarjian
    {
        private readonly IList<int>[] _graph;
        private int _time;
        private readonly int[] _identifiers;
        private readonly int[] _low;
        private readonly List<IList<int>> _connections;

        public CriticalConnectionsTarjian(int n, IList<IList<int>> connections)
        {
            _graph = new List<int>[n];
            _identifiers = new int[n];
            _low = new int[n];
            _connections = [];

            for (int i = 0; i < n; i++)
            {
                _graph[i] = [];
                _identifiers[i] = -1;
            }

            foreach (var connection in connections)
            {
                _graph[connection[0]].Add(connection[1]);
                _graph[connection[1]].Add(connection[0]);
            }
        }

        public List<IList<int>> FindConnections()
        {
            for (int i = 0; i < _identifiers.Length; i++)
            {
                if (_identifiers[i] == -1) DFS(i, -1);
            }

            return _connections;
        }

        private void DFS(int node, int parent)
        {
            _identifiers[node] = _low[node] = _time++;

            foreach (int neighbor in _graph[node])
            {
                if (neighbor == parent) continue;
                if (_identifiers[neighbor] == -1)
                {
                    DFS(neighbor, node);
                    _low[node] = Math.Min(_low[node], _low[neighbor]);

                    if (_low[neighbor] > _identifiers[node]) _connections.Add([node, neighbor]);
                }
                else
                {
                    _low[node] = Math.Min(_low[node], _identifiers[neighbor]);
                }
            }
        }
    }

    public bool CanVisitAllRooms(IList<IList<int>> rooms)
    {
        var roomsCount = rooms.Count;
        var visitedRooms = 0;

        var visited = new HashSet<int>(roomsCount);
        var queue = new Queue<int>();
        queue.Enqueue(0);
        visited.Add(0);

        while (queue.Count > 0)
        {
            var room = queue.Dequeue();
            visitedRooms++;

            foreach (var next in rooms[room])
            {
                if (visited.Contains(next)) continue;
                queue.Enqueue(next);
                visited.Add(next);
            }
        }

        return visitedRooms == roomsCount;
    }
    public bool IsBipartite(int[][] graph)
    {
        int n = graph.Length;
        int[] colors = new int[n];

        var queue = new Queue<int>();

        for (int i = 0; i < n; i++)
        {
            if (colors[i] != 0) continue;

            queue.Enqueue(i);
            colors[i] = 1;

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                var color = colors[node];

                foreach (var neighbor in graph[node])
                {
                    if (colors[neighbor] == color) return false;
                    if (colors[neighbor] == 0)
                    {
                        colors[neighbor] = -color;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        return true;
    }

    public bool JudgeCircle(string moves)
    {
        var x = 0;
        var y = 0;

        foreach (var l in moves)
        {
            if (l == 'U')
            {
                y++;
            }
            else if (l == 'D')
            {
                y--;
            }
            else if (l == 'L')
            {
                x--;
            }
            else if (l == 'R')
            {
                x++;
            }
        }

        return x == 0 && y == 0;
    }

    public int MinCostConnectPoints(int[][] points)
    {
        var n = points.Length;
        var pq = new PriorityQueue<(int u, int v), int>();
        var dsu = new MinCostConnectPointsDSU(n);

        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
            {
                int cost = Math.Abs(points[i][0] - points[j][0]) +
                           Math.Abs(points[i][1] - points[j][1]);
                pq.Enqueue((i, j), cost);
            }

        int result = 0;
        int edgesUsed = 0;

        while (pq.Count > 0 && edgesUsed < n - 1)
        {
            pq.TryDequeue(out var edge, out int cost);
            if (dsu.Union(edge.u, edge.v))
            {
                result += cost;
                edgesUsed++;
            }
        }

        return result;
    }

    private class MinCostConnectPointsDSU
    {
        private readonly int[] _parents;

        public MinCostConnectPointsDSU(int n)
        {
            _parents = new int[n];

            for (int i = 0; i < n; i++)
            {
                _parents[i] = i;
            }
        }

        public bool Union(int node1, int node2)
        {
            var root1 = Find(node1);
            var root2 = Find(node2);

            if (root1 != root2)
            {
                _parents[root1] = root2;
                return true;
            }

            return false;
        }

        public int Find(int node)
        {
            if (_parents[node] != node)
                _parents[node] = Find(_parents[node]);

            return _parents[node];
        }
    }

    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
    {
        int n = s.Length;
        var dsu = new SmallestStringWithSwapsDSU(n);

        foreach (var pair in pairs)
            dsu.Union(pair[0], pair[1]);

        var groups = new Dictionary<int, List<int>>();

        for (int i = 0; i < n; i++)
        {
            int root = dsu.Find(i);

            if (!groups.ContainsKey(root))
                groups[root] = [];

            groups[root].Add(i);
        }

        var result = new char[n];
        foreach (var group in groups.Values)
        {
            var chars = group.Select(i => s[i]).OrderBy(c => c).ToList();
            var indices = group.OrderBy(i => i).ToList();

            for (int i = 0; i < indices.Count; i++)
                result[indices[i]] = chars[i];
        }

        return new string(result);
    }

    private class SmallestStringWithSwapsDSU
    {
        private readonly int[] _parents;
        private readonly int[] _ranks;

        public SmallestStringWithSwapsDSU(int n)
        {
            _parents = new int[n];
            _ranks = new int[n];

            for (int i = 0; i < n; i++)
            {
                _parents[i] = i;
                _ranks[i] = 1;
            }
        }

        public void Union(int node1, int node2)
        {
            var root1 = Find(node1);
            var root2 = Find(node2);

            if (root1 == root2) return;

            if (_ranks[root1] < _ranks[root2])
            {
                _parents[root2] = root1;
                _ranks[root1] += _ranks[root2];
            }
            else
            {
                _parents[root1] = root2;
                _ranks[root2] += _ranks[root1];
            }
        }

        public int Find(int node)
        {
            if (_parents[node] != node)
                _parents[node] = Find(_parents[node]);

            return _parents[node];
        }
    }

    public int MakeConnected(int n, int[][] connections)
    {
        if (connections.Length < n - 1) return -1;

        var dsu = new MakeConnectedDSU(n);

        foreach (var connection in connections)
        {
            dsu.Union(connection[0], connection[1]);
        }

        return dsu.GetRequiredConnections() - 1;
    }

    private class MakeConnectedDSU
    {
        private readonly int[] _parents;
        private readonly int[] _sizes;

        public MakeConnectedDSU(int n)
        {
            _parents = new int[n];
            _sizes = new int[n];

            for (int i = 0; i < n; i++)
            {
                _parents[i] = i;
                _sizes[i] = 1;
            }
        }

        public int GetRequiredConnections()
        {
            var roots = new HashSet<int>();

            for (int i = 0; i < _parents.Length; i++)
            {
                roots.Add(Find(i));
            }

            return roots.Count;
        }

        public void Union(int node1, int node2)
        {
            var root1 = Find(node1);
            var root2 = Find(node2);

            if (root1 == root2) return;

            if (_sizes[root1] < _sizes[root2])
            {
                _parents[root1] = root2;
                _sizes[root2] += _sizes[root1];
            }
            else
            {
                _parents[root2] = root1;
                _sizes[root1] += _sizes[root2];
            }
        }

        private int Find(int node)
        {
            if (_parents[node] != node)
                _parents[node] = Find(_parents[node]);

            return _parents[node];
        }
    }

    public int LongestConsecutive(int[] nums)
    {
        if (nums.Length == 0) return 0;

        var parents = new Dictionary<int, int>();
        var size = new Dictionary<int, int>();

        void Union(int node1, int node2)
        {
            var root1 = Find(node1);
            var root2 = Find(node2);

            if (root1 == root2) return;

            if (size[root1] < size[root2])
            {
                Console.WriteLine($"Changing parents {parents[root1]} on {root2}");
                parents[root1] = root2;
                Console.WriteLine($"Changing size {size[root2]} + {size[root1]}");
                size[root2] += size[root1];
            }
            else
            {
                Console.WriteLine($"Changing parents {parents[root2]} on {root1}");
                parents[root2] = root1;
                Console.WriteLine($"Changing size {size[root1]} + {size[root2]}");
                size[root1] += size[root2];
            }
        }

        int Find(int node)
        {
            if (parents[node] != node) parents[node] = Find(parents[node]);
            return parents[node];
        }

        foreach (int num in nums)
        {
            Console.Write("Parents\t");
            DisplayDictionary(parents);

            Console.Write("Sizes\t");
            DisplayDictionary(size);

            if (parents.ContainsKey(num)) continue;

            parents[num] = num;
            size[num] = 1;

            if (parents.ContainsKey(num - 1))
            {
                Console.WriteLine($"Found {num} - 1");
                Union(num, num - 1);
            }

            if (parents.ContainsKey(num + 1))
            {
                Console.WriteLine($"Found {num} + 1");
                Union(num, num + 1);
            }
        }

        return size.Values.Max();
    }

    private void DisplayDictionary(IDictionary<int, int> dictionary)
    {
        foreach (var pair in dictionary)
        {
            Console.Write($"[{pair.Key}-{pair.Value}]");
        }
        Console.WriteLine();
    }

    public int[] FindRedundantConnection(int[][] edges)
    {
        var dsu = new FindRedundantConnectionDSU(edges.Length);

        for (int i = 0; i < edges.Length; i++)
        {
            if (!dsu.Union(edges[i][0], edges[i][1]))
            {
                return [edges[i][0], edges[i][1]];
            }
        }

        return [0];
    }

    private class FindRedundantConnectionDSU
    {
        private readonly int[] parents;
        private readonly int[] ranks;

        public FindRedundantConnectionDSU(int size)
        {
            parents = new int[size + 1];
            ranks = new int[size + 1];

            for (int i = 0; i < size + 1; i++)
            {
                parents[i] = i;
            }
        }

        public bool Union(int node1, int node2)
        {
            var root1 = Find(node1);
            var root2 = Find(node2);

            if (root1 == root2)
            {
                return false;
            }

            if (ranks[root1] < ranks[root2])
            {
                parents[root1] = root2;
                ranks[root1] += ranks[root2];
            }
            else
            {
                parents[root2] = root1;
                ranks[root2] += ranks[root1];
            }

            return true;
        }

        public int Find(int node)
        {
            if (parents[node] != node)
                parents[node] = Find(parents[node]);

            return parents[node];
        }
    }

    public int FindCircleNum(int[][] isConnected)
    {
        int n = isConnected.Length;
        var dsu = new FindCircleNumDSU(n);

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (isConnected[i][j] == 1) dsu.Union(i, j);
            }
        }

        var roots = new HashSet<int>();
        for (int i = 0; i < n; i++)
            roots.Add(dsu.Find(i));

        return roots.Count;
    }

    private class FindCircleNumDSU
    {
        private readonly int[] parents;
        private readonly int[] ranks;

        public FindCircleNumDSU(int n)
        {
            parents = new int[n];
            ranks = new int[n];

            for (int i = 0; i < n; i++)
            {
                parents[i] = i;
                ranks[i] = 1;
            }
        }

        public void Union(int node1, int node2)
        {
            var root1 = Find(node1);
            var root2 = Find(node2);

            if (root1 == root2) return;

            if (ranks[root1] < ranks[root2])
            {
                parents[root1] = root2;
            }
            else if (ranks[root1] > ranks[root2])
            {
                parents[root2] = root1;
            }
            else
            {
                parents[root2] = root1;
                ranks[root1]++;
            }
        }

        public int Find(int node)
        {
            if (parents[node] != node)
                parents[node] = Find(parents[node]);

            return parents[node];
        }
    }

    public IList<int> EventualSafeNodes(int[][] graph)
    {
        var myGraph = new List<int>[graph.Length];
        var degree = new int[graph.Length];

        for (int i = 0; i < graph.Length; i++)
        {
            myGraph[i] = [];
        }

        for (int i = 0; i < graph.Length; i++)
        {
            for (int j = 0; j < graph[i].Length; j++)
            {
                myGraph[graph[i][j]].Add(i);
            }

            degree[i] = graph[i].Length;
        }

        var queue = new Queue<int>();

        for (int i = 0; i < degree.Length; i++)
        {
            if (degree[i] == 0) queue.Enqueue(i);
        }

        var result = new List<int>();

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();

            foreach (var neighbor in myGraph[node])
            {
                degree[neighbor]--;

                if (degree[neighbor] == 0)
                    queue.Enqueue(neighbor);
            }
        }

        for (int i = 0; i < degree.Length; i++)
        {
            if (degree[i] == 0) result.Add(i);
        }

        return result;
    }

    public IList<int> FindMinHeightTrees(int n, int[][] edges)
    {
        if (n == 1) return [0];

        var graph = new List<int>[n];
        var inDegree = new int[n];

        for (int i = 0; i < n; i++)
        {
            graph[i] = [];
        }

        foreach (var edge in edges)
        {
            graph[edge[0]].Add(edge[1]);
            graph[edge[1]].Add(edge[0]);
            inDegree[edge[0]]++;
            inDegree[edge[1]]++;
        }

        var queue = new Queue<int>();

        for (int i = 0; i < inDegree.Length; i++)
        {
            if (inDegree[i] == 1) queue.Enqueue(i);
        }

        var remaming = n;

        while (remaming > 2 && queue.Count > 0)
        {
            var size = queue.Count;
            remaming -= size;

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();
                foreach (var next in graph[node])
                {
                    inDegree[next]--;
                    if (inDegree[next] == 1) queue.Enqueue(next);
                }
            }
        }

        return [.. queue];
    }

    public IList<string> FindAllRecipes(string[] recipes, IList<IList<string>> ingredients, string[] supplies)
    {
        if (recipes.Length == 0 || supplies.Length == 0) return [];

        var graph = new Dictionary<string, List<string>>();
        var inDegree = new Dictionary<string, int>();

        for (int i = 0; i < recipes.Length; i++)
        {
            var recipe = recipes[i];
            inDegree[recipe] = ingredients[i].Count;

            foreach (var ingredient in ingredients[i])
            {
                if (!graph.ContainsKey(ingredient)) graph.Add(ingredient, []);
                graph[ingredient].Add(recipe);
            }
        }

        var result = new List<string>();
        var queue = new Queue<string>();

        foreach (var supply in supplies)
        {
            queue.Enqueue(supply);
        }

        while (queue.Count > 0)
        {
            var ingridient = queue.Dequeue();

            if (!graph.ContainsKey(ingridient)) continue;

            foreach (var recipe in graph[ingridient])
            {
                inDegree[recipe]--;
                if (inDegree[recipe] == 0)
                {
                    result.Add(recipe);
                    queue.Enqueue(recipe);
                }
            }
        }

        return result;
    }

    public IList<bool> CheckIfPrerequisite(int numCourses, int[][] prerequisites, int[][] queries)
    {
        var graph = new List<int>[numCourses];

        for (int i = 0; i < numCourses; i++)
        {
            graph[i] = [];
        }

        foreach (var p in prerequisites)
        {
            graph[p[0]].Add(p[1]);
        }

        var queue = new Queue<int>();
        var result = new bool[queries.Length];

        for (int i = 0; i < queries.Length; i++)
        {
            var from = queries[i][0];
            var to = queries[i][1];
            queue.Enqueue(from);

            var visited = new bool[numCourses];

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();

                foreach (var next in graph[node])
                {
                    if (visited[next]) continue;
                    if (next == to)
                    {
                        result[i] = true;
                        queue.Clear();
                        break;
                    }

                    queue.Enqueue(next);
                    visited[next] = true;
                }
            }
        }

        return result;
    }

    public int FindCheapestPrice(int n, int[][] flights, int src, int dst, int k)
    {
        var graph = new List<(int node, int cost)>[n];

        for (int i = 0; i < n; i++)
        {
            graph[i] = [];
        }

        foreach (var flight in flights)
        {
            graph[flight[0]].Add((flight[1], flight[2]));
        }

        var queue = new PriorityQueue<(int node, int stops), int>();
        queue.Enqueue((src, -1), 0);

        var visited = new int[n, k + 1];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j <= k; j++)
            {
                visited[i, j] = int.MaxValue;
            }
        }

        while (queue.Count > 0)
        {
            queue.TryDequeue(out var current, out var currentCost);

            if (current.node == dst)
                return currentCost;

            foreach (var (node, cost) in graph[current.node])
            {
                var stopsCount = current.stops + 1;
                var newCost = currentCost + cost;

                if (stopsCount > k) continue;

                if (newCost < visited[node, stopsCount])
                {
                    queue.Enqueue((node, stopsCount), newCost);
                    visited[node, stopsCount] = newCost;
                }
            }
        }

        return -1;
    }

    public double MaxProbability(int n, int[][] edges, double[] succProb, int start_node, int end_node)
    {
        var graph = new List<(int node, double success)>[n];
        var visited = new double[n];

        for (int i = 0; i < n; i++)
        {
            graph[i] = [];
        }

        for (int i = 0; i < edges.Length; i++)
        {
            graph[edges[i][0]].Add((edges[i][1], succProb[i]));
            graph[edges[i][1]].Add((edges[i][0], succProb[i]));
        }

        var queue = new PriorityQueue<int, double>();
        queue.Enqueue(start_node, -1D);
        visited[start_node] = double.MinValue;

        while (queue.Count > 0)
        {
            queue.TryDequeue(out var currentNode, out var success);

            if (currentNode == end_node)
            {
                return Math.Abs(success);
            }

            foreach (var neighbor in graph[currentNode])
            {
                var newSuccess = success * neighbor.success;
                if (visited[neighbor.node] <= newSuccess) continue;

                queue.Enqueue(neighbor.node, newSuccess);
                visited[neighbor.node] = newSuccess;
            }
        }

        return 0;
    }

    public int MinimumEffortPath(int[][] heights)
    {
        var efforts = new int[heights.Length, heights[0].Length];

        for (int i = 0; i < heights.Length; i++)
        {
            for (int j = 0; j < heights[i].Length; j++)
            {
                efforts[i, j] = int.MaxValue;
            }
        }

        efforts[0, 0] = 0;

        var queue = new PriorityQueue<(int row, int column), int>();
        queue.Enqueue((0, 0), 0);

        Span<(short rowShift, short columnShift)> directions = [(-1, 0), (0, -1), (1, 0), (0, 1)];

        while (queue.Count > 0)
        {
            queue.TryDequeue(out (int row, int column) node, out var effort);

            if (node.row == heights.Length - 1 && node.column == heights[node.row].Length - 1)
            {
                return effort;
            }

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = rowShift + node.row;
                var shiftedColumn = columnShift + node.column;

                if (shiftedRow < 0 ||
                    shiftedRow >= heights.Length ||
                    shiftedColumn < 0 ||
                    shiftedColumn >= heights[shiftedRow].Length)
                    continue;

                var shiftedEffort = Math.Abs(heights[node.row][node.column] - heights[shiftedRow][shiftedColumn]);

                if (shiftedEffort >= efforts[shiftedRow, shiftedColumn])
                    continue;

                queue.Enqueue((shiftedRow, shiftedColumn), Math.Max(shiftedEffort, effort));
                efforts[shiftedRow, shiftedColumn] = Math.Max(shiftedEffort, effort);
            }
        }

        return -1;
    }

    public int NetworkDelayTime(int[][] times, int n, int k)
    {
        var graph = new List<(int node, int distance)>[n + 1];
        var distances = new int[n + 1];

        for (int i = 0; i <= n; i++)
        {
            graph[i] = [];
        }

        Array.Fill(distances, int.MaxValue);

        distances[k] = 0;

        foreach (var time in times)
        {
            graph[time[0]].Add((time[1], time[2]));
        }

        var queue = new Queue<(int currentNode, int currentDistance)>();
        queue.Enqueue((k, 0));

        while (queue.Count > 0)
        {
            var (currentNode, currentDistance) = queue.Dequeue();
            if (currentDistance > distances[currentNode]) continue;

            foreach (var (node, distance) in graph[currentNode])
            {
                var newDistance = currentDistance + distance;
                if (newDistance >= distances[node]) continue;
                distances[node] = newDistance;
                queue.Enqueue((node, newDistance));
            }
        }

        var max = 0;

        for (int i = 1; i <= n; i++)
        {
            if (distances[i] == int.MaxValue) return -1;
            max = Math.Max(max, distances[i]);
        }

        return max;
    }

    public int NumIslands(char[][] grid)
    {
        var result = 0;
        var visited = new bool[grid.Length, grid[0].Length];
        var queue = new Queue<(int row, int column)>();

        Span<(short rowShift, short columnShift)> directions = [(-1, 0), (0, -1), (1, 0), (0, 1)];

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == '1' && !visited[i, j])
                {
                    result++;
                    queue.Enqueue((i, j));
                    visited[i, j] = true;

                    while (queue.Count > 0)
                    {
                        var (row, column) = queue.Dequeue();

                        foreach (var (rowShift, columnShift) in directions)
                        {
                            var shiftedRow = row + rowShift;
                            var shiftedColumn = column + columnShift;

                            if (shiftedRow < 0 ||
                                shiftedRow >= grid.Length ||
                                shiftedColumn < 0 ||
                                shiftedColumn >= grid[0].Length ||
                                grid[shiftedRow][shiftedColumn] == '0' ||
                                visited[shiftedRow, shiftedColumn])
                                continue;

                            queue.Enqueue((shiftedRow, shiftedColumn));
                            visited[shiftedRow, shiftedColumn] = true;
                        }
                    }
                }
            }
        }

        return result;
    }

    public int ShortestPath(int[][] grid, int k)
    {
        var visited = new int[grid.Length, grid[0].Length, k + 1];

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                for (int h = 0; h <= k; h++)
                {
                    visited[i, j, h] = int.MaxValue;
                }
            }
        }

        var queue = new Queue<(int row, int column, int brokenWalls)>();
        queue.Enqueue((0, 0, 0));
        visited[0, 0, 0] = 0;

        Span<(short rowShift, short columnShift)> directions = [(-1, 0), (0, -1), (1, 0), (0, 1)];

        while (queue.Count > 0)
        {
            var (row, column, brokenWalls) = queue.Dequeue();
            var steps = visited[row, column, brokenWalls];

            if (row == grid.Length - 1 && column == grid[row].Length - 1)
            {
                return steps;
            }

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = row + rowShift;
                var shiftedColumn = column + columnShift;

                if (shiftedRow < 0 || shiftedRow >= grid.Length || shiftedColumn < 0 || shiftedColumn >= grid[0].Length)
                    continue;

                int newBrokenWalls = brokenWalls + (grid[shiftedRow][shiftedColumn] == 1 ? 1 : 0);

                if (newBrokenWalls > k)
                    continue;

                if (steps + 1 >= visited[shiftedRow, shiftedColumn, newBrokenWalls])
                    continue;

                visited[shiftedRow, shiftedColumn, newBrokenWalls] = steps + 1;
                queue.Enqueue((shiftedRow, shiftedColumn, newBrokenWalls));
            }
        }

        return -1;
    }

    public string SmallestEquivalentString(string s1, string s2, string baseStr)
    {
        var parents = new int[26];

        for (int i = 0; i < parents.Length; i++)
        {
            parents[i] = i;
        }

        for (int i = 0; i < s1.Length; i++)
        {
            SmallestEquivalentStringUnion(s1[i] - 'a', s2[i] - 'a', parents);
        }

        Span<char> span = stackalloc char[baseStr.Length];

        for (int i = 0; i < baseStr.Length; i++)
        {
            var root = SmallestEquivalentStringFind(baseStr[i] - 'a', parents);
            span[i] = (char)(root + 'a');
        }

        return new string(span);
    }

    private void SmallestEquivalentStringUnion(int node1, int node2, int[] parents)
    {
        var root1 = SmallestEquivalentStringFind(node1, parents);
        var root2 = SmallestEquivalentStringFind(node2, parents);

        if (root1 == root2) return;

        if (root1 < root2) parents[root2] = root1;
        else parents[root1] = root2;
    }

    private int SmallestEquivalentStringFind(int node, int[] parents)
    {
        if (parents[node] == node) return node;
        return SmallestEquivalentStringFind(parents[node], parents);
    }

    public bool EquationsPossible(string[] equations)
    {
        var parents = new int[26];
        var ranks = new int[26];

        for (int i = 0; i < parents.Length; i++)
        {
            parents[i] = i;
        }

        foreach (var equation in equations)
        {
            if (equation[1] == '=')
            {
                EquationsPossibleUnion(parents[equation[0] - 'a'], parents[equation[3] - 'a'], parents, ranks);
            }
        }

        foreach (var equation in equations)
        {
            if (equation[1] == '!')
            {
                var node1 = EquationsPossibleFind(parents[equation[0] - 'a'], parents);
                var node2 = EquationsPossibleFind(parents[equation[3] - 'a'], parents);

                if (EquationsPossibleFind(node1, parents) == EquationsPossibleFind(node2, parents))
                    return false;
            }
        }

        return true;
    }

    private void EquationsPossibleUnion(int node1, int node2, int[] parents, int[] ranks)
    {
        var root1 = EquationsPossibleFind(node1, parents);
        var root2 = EquationsPossibleFind(node2, parents);

        if (root1 == root2) return;

        if (ranks[root1] < ranks[root2]) parents[root1] = root2;
        else if (ranks[root1] > ranks[root2]) parents[root2] = root1;
        else
        {
            parents[root2] = root1;
            ranks[root1]++;
        }
    }

    private int EquationsPossibleFind(int node, int[] parents)
    {
        if (parents[node] == node) return parents[node];
        return EquationsPossibleFind(parents[node], parents);
    }

    public bool AreSimilar(int[][] mat, int k)
    {
        var arr = new int[mat.Length][];

        for (int i = 0; i < mat.Length; i++)
        {
            arr[i] = new int[mat[i].Length];
            Array.Copy(mat[i], arr[i], mat[i].Length);
        }

        for (int i = 0; i < k; i++)
        {
            for (int row = 0; row < arr.Length; row++)
            {
                if (row % 2 == 0)
                {
                    var last = arr[row][0];
                    for (int c = 0; c < arr[row].Length - 1; c++)
                    {
                        arr[row][c] = arr[row][c + 1];
                    }

                    arr[row][arr[row].Length - 1] = last;
                }
                else
                {
                    var first = arr[row][arr[row].Length - 1];
                    for (int c = arr[row].Length - 1; c >= 1; c--)
                    {
                        arr[row][c] = arr[row][c - 1];
                    }

                    arr[row][0] = first;
                }
            }
        }

        for (int row = 0; row < arr.Length; row++)
        {
            for (int column = 0; column < arr[row].Length; column++)
            {
                if (mat[row][column] != arr[row][column])
                    return false;
            }
        }

        return true;
    }


    public IList<IList<string>> AccountsMerge(IList<IList<string>> accounts)
    {
        var parents = new int[accounts.Count];
        var sizes = new int[accounts.Count];

        var graph = new Dictionary<string, int>();

        var result = new List<IList<string>>();

        for (int i = 0; i < parents.Length; i++)
        {
            parents[i] = i;
            sizes[i] = i;
        }

        for (int i = 0; i < accounts.Count; i++)
        {
            for (int j = 1; j < accounts[i].Count; j++)
            {
                if (!graph.ContainsKey(accounts[i][j]))
                {
                    graph.Add(accounts[i][j], i);
                }
                else
                {
                    AccountsMergeUnion(graph[accounts[i][j]], i, parents, sizes);
                }
            }
        }

        var dict = new Dictionary<int, HashSet<string>>();

        foreach (var pair in graph)
        {
            var parentIndex = AccountsMergeFind(pair.Value, parents);

            if (!dict.ContainsKey(parentIndex)) dict[parentIndex] = [];
            dict[parentIndex].Add(pair.Key);
        }

        foreach (var pair in dict)
        {
            var list = new List<string>
            {
                accounts[pair.Key][0]
            };

            list.AddRange(pair.Value.Order(StringComparer.Ordinal));
            result.Add(list);
        }

        return result;
    }

    private void AccountsMergeUnion(int node1, int node2, int[] parents, int[] sizes)
    {
        int root1 = AccountsMergeFind(node1, parents);
        int root2 = AccountsMergeFind(node2, parents);

        if (root1 == root2) return;

        if (sizes[root1] < sizes[root2])
        {
            parents[root1] = root2;
            sizes[root2] += sizes[root1];
        }
        else
        {
            parents[root2] = root1;
            sizes[root1] += sizes[root2];
        }
    }

    private int AccountsMergeFind(int node, int[] parents)
    {
        if (parents[node] != node)
        {
            parents[node] = AccountsMergeFind(parents[node], parents);
        }

        return parents[node];
    }

    public int MaximalNetworkRank(int n, int[][] roads)
    {
        var graph = new HashSet<int>[n];

        for (int i = 0; i < graph.Length; i++)
        {
            graph[i] = [];
        }

        foreach (var road in roads)
        {
            graph[road[0]].Add(road[1]);
            graph[road[1]].Add(road[0]);
        }

        var max = 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                var rank = graph[i].Count + graph[j].Count;

                if (graph[i].Contains(j)) rank--;

                max = Math.Max(max, rank);
            }
        }

        return max;
    }

    public IList<int> FindSmallestSetOfVertices(int n, IList<IList<int>> edges)
    {
        var result = new List<int>();
        var parents = new bool[n];

        foreach (var edge in edges)
        {
            parents[edge[1]] = true;
        }

        for (int i = 0; i < parents.Length; i++)
        {
            if (!parents[i]) result.Add(i);
        }

        return result;
    }

    public int FindJudge(int n, int[][] trust)
    {
        var trusts = new int[n + 1];
        var trustedBy = new int[n + 1];

        foreach (var i in trust)
        {
            trusts[i[0]]++;
            trustedBy[i[1]]++;
        }

        for (var i = 1; i <= n; i++)
        {
            if (trusts[i] == 0 && trustedBy[i] == n - 1)
            {
                return i;
            }
        }

        return -1;
    }

    public int ClosedIsland(int[][] grid)
    {
        var islandCount = 0;

        for (int i = 0; i < grid.Length; i++)
            if (grid[i][0] == 0)
                ClosedIslandDFS(grid, i, 0);

        for (int i = 0; i < grid.Length; i++)
            if (grid[i][^1] == 0)
                ClosedIslandDFS(grid, i, grid[i].Length - 1);

        for (int i = 0; i < grid[0].Length; i++)
            if (grid[0][i] == 0)
                ClosedIslandDFS(grid, 0, i);

        for (int i = 0; i < grid[0].Length; i++)
            if (grid[^1][i] == 0)
                ClosedIslandDFS(grid, grid.Length - 1, i);

        for (int row = 0; row < grid.Length; row++)
        {
            for (int column = 0; column < grid[row].Length; column++)
            {
                if (grid[row][column] == 0)
                {
                    ClosedIslandDFS(grid, row, column);
                    islandCount++;
                }
            }
        }

        return islandCount;
    }

    private void ClosedIslandDFS(int[][] grid, int row, int column)
    {
        if (row < 0 || row >= grid.Length || column < 0 || column >= grid[row].Length)
        {
            return;
        }

        if (grid[row][column] == 1 || grid[row][column] == 2)
        {
            return;
        }

        grid[row][column] = 2;

        ClosedIslandDFS(grid, row + 1, column);
        ClosedIslandDFS(grid, row - 1, column);
        ClosedIslandDFS(grid, row, column + 1);
        ClosedIslandDFS(grid, row, column - 1);
    }

    public int NumEnclaves(int[][] grid)
    {
        var result = 0;

        for (int i = 0; i < grid.Length; i++)
            if (grid[i][0] == 1)
                NumEnclavesDFS(grid, i, 0);

        for (int i = 0; i < grid.Length; i++)
            if (grid[i][^1] == 1)
                NumEnclavesDFS(grid, i, grid[i].Length - 1);

        for (int i = 0; i < grid[0].Length; i++)
            if (grid[0][i] == 1)
                NumEnclavesDFS(grid, 0, i);

        for (int i = 0; i < grid[0].Length; i++)
            if (grid[^1][i] == 1)
                NumEnclavesDFS(grid, grid.Length - 1, i);

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
                if (grid[i][j] == 1) result++;
        }

        return result;
    }

    private void NumEnclavesDFS(int[][] grid, int row, int column)
    {
        if (row < 0 || row >= grid.Length || column < 0 || column >= grid[row].Length)
        {
            return;
        }

        if (grid[row][column] == 0) return;

        grid[row][column] = 0;

        NumEnclavesDFS(grid, row + 1, column);
        NumEnclavesDFS(grid, row - 1, column);
        NumEnclavesDFS(grid, row, column + 1);
        NumEnclavesDFS(grid, row, column - 1);
    }

    public IList<int> DistanceK(TreeNode root, TreeNode target, int k)
    {
        if (root == null) return [];

        var graph = new Dictionary<int, List<int>>();

        var graphQueue = new Queue<TreeNode>();
        graphQueue.Enqueue(root);

        while (graphQueue.Count > 0)
        {
            var node = graphQueue.Dequeue();
            if (!graph.ContainsKey(node.val)) graph[node.val] = [];

            if (node.left != null)
            {
                if (!graph.ContainsKey(node.left.val)) graph[node.left.val] = [];
                graph[node.left.val].Add(node.val);
                graph[node.val].Add(node.left.val);
                graphQueue.Enqueue(node.left);
            }

            if (node.right != null)
            {
                if (!graph.ContainsKey(node.right.val)) graph[node.right.val] = [];
                graph[node.right.val].Add(node.val);
                graph[node.val].Add(node.right.val);
                graphQueue.Enqueue(node.right);
            }
        }

        var queue = new Queue<int>();
        queue.Enqueue(target.val);

        var visited = new HashSet<int>();

        var length = 0;

        while (queue.Count > 0 && length < k)
        {
            var size = queue.Count;

            for (int i = 0; i < size; i++)
            {
                var currentNode = queue.Dequeue();

                visited.Add(currentNode);

                foreach (var neighbor in graph[currentNode])
                {
                    if (!visited.Contains(neighbor)) queue.Enqueue(neighbor);
                }
            }

            length++;
        }

        return [.. queue];
    }

    public int ShortestPathBinaryMatrix(int[][] grid)
    {
        var result = -1;

        if (grid[0][0] != 0) return result;

        var queue = new Queue<(int row, int column, int length)>();
        queue.Enqueue((0, 0, 1));

        Span<(short rowShift, short columnShift)> directions =
        [
            (1, 0),
            (-1, 0),
            (0, 1),
            (0, -1),
            (1, 1),
            (-1, 1),
            (1, -1),
            (-1, -1)

        ];

        while (queue.Count > 0)
        {
            var (row, column, length) = queue.Dequeue();

            if (row == grid.Length - 1 && column == grid.Length - 1)
            {
                return length;
            }

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = row + rowShift;
                var shiftedColumn = column + columnShift;

                if (shiftedRow < 0 ||
                    shiftedColumn < 0 ||
                    shiftedRow >= grid.Length ||
                    shiftedColumn >= grid[shiftedRow].Length ||
                    grid[shiftedRow][shiftedColumn] == 1)
                    continue;

                queue.Enqueue((shiftedRow, shiftedColumn, length + 1));
                grid[shiftedRow][shiftedColumn] = 1;
            }
        }

        return result;
    }

    public int[][] UpdateMatrix(int[][] mat)
    {
        var queue = new Queue<(int row, int column)>();

        for (int row = 0; row < mat.Length; row++)
        {
            for (int column = 0; column < mat[row].Length; column++)
            {
                if (mat[row][column] == 0) queue.Enqueue((row, column));
                else mat[row][column] = int.MaxValue;
            }
        }

        Span<(short rowShift, short columnShift)> directions = [(-1, 0), (0, -1), (1, 0), (0, 1)];

        while (queue.Count > 0)
        {
            var (row, column) = queue.Dequeue();

            foreach (var (rowShift, columnShift) in directions)
            {
                var shiftedRow = row + rowShift;
                var shiftedColumn = column + columnShift;

                if (shiftedRow >= 0 &&
                    shiftedColumn >= 0 &&
                    shiftedRow < mat.Length &&
                    shiftedColumn < mat[shiftedRow].Length &&
                    mat[shiftedRow][shiftedColumn] > mat[shiftedRow][shiftedColumn] + 1)
                {
                    queue.Enqueue((shiftedRow, shiftedColumn));
                    mat[shiftedRow][shiftedColumn] = mat[row][column] + 1;
                }
            }
        }

        return mat;
    }

    public bool CanReach(int[] arr, int start)
    {
        var queue = new Queue<int>();
        queue.Enqueue(start);

        var visited = new bool[arr.Length];

        while (queue.Count > 0)
        {
            var index = queue.Dequeue();

            if (visited[index]) continue;
            visited[index] = true;

            var value = arr[index];

            if (value == 0) return true;

            if (index + value < arr.Length)
            {
                queue.Enqueue(value + index);
            }

            if (index - value >= 0)
            {
                queue.Enqueue(index - value);
            }

        }

        return false;
    }

    public int LadderLength(string beginWord, string endWord, IList<string> wordList)
    {
        if (beginWord == endWord) return 0;
        if (wordList.Count == 0) return 0;
        var words = wordList.ToHashSet();

        if (!words.Contains(endWord)) return 0;

        var queue = new Queue<(string currentWOrd, int length)>();
        queue.Enqueue((beginWord, 0));

        while (queue.Count > 0)
        {
            var (currentWord, length) = queue.Dequeue();
            if (currentWord == endWord)
                return length;

            foreach (var word in words)
            {
                var difference = 0;
                for (int i = 0; i < word.Length; i++)
                {
                    if (word[i] != currentWord[i]) difference++;
                }

                if (difference > 1) continue;
                queue.Enqueue((word, length + 1));
                words.Remove(word);
            }
        }

        return 0;
    }

    public int MinMutation(string startGene, string endGene, string[] bank)
    {
        if (bank.Length == 0) return -1;
        var bankSet = new HashSet<string>(bank);
        if (!bank.Contains(endGene)) return -1;
        var genes = new char[] { 'A', 'G', 'T', 'C' };

        var queue = new Queue<(char[] g, int l)>();
        queue.Enqueue(([.. startGene], 0));

        var visited = new HashSet<string>();
        visited.Add(startGene);

        while (queue.Count > 0)
        {
            var (gene, length) = queue.Dequeue();

            for (int i = 0; i < gene.Length; i++)
            {
                var letter = gene[i];
                foreach (var g in genes)
                {
                    if (g == gene[i]) continue;
                    gene[i] = g;

                    var newGene = new string(gene);

                    if (visited.Contains(newGene)) continue;
                    visited.Add(newGene);

                    if (newGene == endGene)
                        return length + 1;

                    if (bankSet.Contains(newGene))
                    {
                        queue.Enqueue(([.. newGene], length + 1));
                    }
                }
                gene[i] = letter;
            }
        }

        return -1;
    }

    public int ShortestBridge(int[][] grid)
    {
        int n = grid.Length;
        bool[,] visited = new bool[n, n];

        Queue<(int row, int column)> queue = new Queue<(int row, int column)>();
        bool found = false;
        var directions = new (short rowShift, short columnShift)[4] { (-1, 0), (0, -1), (1, 0), (0, 1) };


        for (int row = 0; row < n; row++)
        {
            if (found) break;
            for (int column = 0; column < n; column++)
            {
                if (grid[row][column] == 1)
                {
                    ShortestBridgeDFS(grid, visited, queue, row, column);
                    found = true;
                    break;
                }
            }
        }

        int steps = 0;

        while (queue.Count > 0)
        {
            int size = queue.Count;
            for (int i = 0; i < size; i++)
            {
                var (row, column) = queue.Dequeue();

                foreach (var (rowShift, columnShift) in directions)
                {
                    var newRow = rowShift + row;
                    var newColumn = columnShift + column;

                    if (newRow >= 0 && newRow < n && newColumn >= 0 && newColumn < n && !visited[newRow, newColumn])
                    {
                        if (grid[newRow][newColumn] == 1)
                        {
                            return steps;
                        }

                        visited[newRow, newColumn] = true;
                        queue.Enqueue((newRow, newColumn));
                    }
                }
            }
            steps++;
        }

        return -1;
    }

    private void ShortestBridgeDFS(int[][] grid, bool[,] visited, Queue<(int r, int c)> queue, int row, int column)
    {
        int n = grid.Length;
        if (row < 0 || row >= n || column < 0 || column >= n || visited[row, column] || grid[row][column] != 1)
        {
            return;
        }

        visited[row, column] = true;
        queue.Enqueue((row, column));

        ShortestBridgeDFS(grid, visited, queue, row + 1, column);
        ShortestBridgeDFS(grid, visited, queue, row - 1, column);
        ShortestBridgeDFS(grid, visited, queue, row, column + 1);
        ShortestBridgeDFS(grid, visited, queue, row, column - 1);
    }

    public int NearestExit(char[][] maze, int[] entrance)
    {
        var result = int.MaxValue;
        var visited = new bool[maze.Length, maze[0].Length];

        var queue = new Queue<(int row, int column, int length)>();
        queue.Enqueue((entrance[0], entrance[1], -1));

        while (queue.Count > 0)
        {
            var (row, column, length) = queue.Dequeue();

            if (row < 0 || row >= maze.Length || column < 0 || column >= maze[row].Length)
            {
                if (length > 0) result = Math.Min(result, length);
                continue;
            }

            if (visited[row, column]) continue;

            visited[row, column] = true;
            length++;

            if (maze[row][column] == '+') continue;

            queue.Enqueue((row + 1, column, length));
            queue.Enqueue((row - 1, column, length));
            queue.Enqueue((row, column + 1, length));
            queue.Enqueue((row, column - 1, length));
        }

        return result == int.MaxValue ? -1 : result;
    }

    private List<int>[] _graph;
    private int[] _discovery;
    private int[] _lowLink;
    private bool[] _visited;
    private List<IList<int>> _criticalConnections;
    private int _timer;

    public IList<IList<int>> CriticalConnections1(int n, IList<IList<int>> connections)
    {
        _graph = new List<int>[n];

        for (int i = 0; i < n; i++)
        {
            _graph[i] = [];
        }

        _discovery = new int[n];
        _lowLink = new int[n];
        _visited = new bool[n];
        _criticalConnections = [];
        _timer = 0;

        foreach (var connection in connections)
        {
            int edge = connection[0];
            int vertex = connection[1];
            _graph[edge].Add(vertex);
            _graph[vertex].Add(edge);
        }

        for (int i = 0; i < n; i++)
        {
            if (!_visited[i])
            {
                CriticalConnectionsDFS(i, -1);
            }
        }

        return _criticalConnections;
    }

    private void CriticalConnectionsDFS(int node, int parentNode)
    {
        _visited[node] = true;
        _discovery[node] = _lowLink[node] = ++_timer;

        foreach (var neighbor in _graph[node])
        {
            if (neighbor == parentNode) continue;

            if (!_visited[neighbor])
            {
                CriticalConnectionsDFS(neighbor, node);

                _lowLink[node] = Math.Min(_lowLink[node], _lowLink[neighbor]);

                if (_lowLink[neighbor] > _discovery[node])
                {
                    _criticalConnections.Add([node, neighbor]);
                }
            }
            else
            {
                _lowLink[node] = Math.Min(_lowLink[node], _discovery[neighbor]);
            }
        }
    }

    public int MinReorder(int n, int[][] connections)
    {
        var result = 0;
        var graph = new List<(int node, bool incomming)>[n];

        for (int i = 0; i < n; i++)
        {
            graph[i] = [];
        }

        foreach (var connection in connections)
        {
            var vertex = connection[0];
            var edge = connection[1];
            graph[vertex].Add((edge, false));
            graph[edge].Add((vertex, true));
        }

        var queue = new Queue<int>();
        queue.Enqueue(0);

        var visited = new bool[n];
        visited[0] = true;

        while (queue.Count > 0)
        {
            var startNode = queue.Dequeue();

            foreach ((int node, bool incoming) in graph[startNode])
            {
                if (visited[node]) continue;
                if (!incoming) result++;

                queue.Enqueue(node);
                visited[node] = true;
            }
        }

        return result;
    }

    public IList<IList<int>> AllPathsSourceTarget(int[][] graph)
    {
        IList<IList<int>> result = new List<IList<int>>();

        AllPathsSourceTargetDFS(graph, 0, [], result);

        return result;
    }

    private void AllPathsSourceTargetDFS(int[][] graph, int node, IList<int> current, IList<IList<int>> paths)
    {
        current.Add(node);

        if (node == graph.Length - 1)
        {
            paths.Add(current);
            return;
        }

        foreach (var neighbor in graph[node])
        {
            AllPathsSourceTargetDFS(graph, neighbor, [.. current], paths);
        }
    }

    public int NumOfMinutes(int n, int headID, int[] manager, int[] informTime)
    {
        var graph = new List<int>[n];

        for (int i = 0; i < n; i++)
        {
            graph[i] = [];
        }

        for (int i = 0; i < manager.Length; i++)
        {
            if (manager[i] != -1) graph[manager[i]].Add(i);
        }

        var result = 0;

        var queue = new Queue<(int node, int minutes)>();
        queue.Enqueue((headID, 0));

        while (queue.Count > 0)
        {
            var (node, minutes) = queue.Dequeue();
            result = Math.Max(minutes, result);

            foreach (var neighbor in graph[node])
            {
                queue.Enqueue((neighbor, minutes + informTime[node]));
            }
        }

        return result;
    }

    public int[] ShortestAlternatingPaths(int n, int[][] redEdges, int[][] blueEdges)
    {
        var redGraph = new List<int>[n];
        var blueGraph = new List<int>[n];

        for (int i = 0; i < n; i++)
        {
            redGraph[i] = [];
            blueGraph[i] = [];
        }

        foreach (var edge in redEdges) redGraph[edge[0]].Add(edge[1]);

        foreach (var edge in blueEdges) blueGraph[edge[0]].Add(edge[1]);

        var result = new int[n];
        Array.Fill(result, -1);

        var queue = new Queue<(int node, int length, short color)>();
        queue.Enqueue((0, 0, 1));
        queue.Enqueue((0, 0, 2));

        var visited = new HashSet<(int node, short color)>
        {
            (0, 1),
            (0, 2)
        };

        while (queue.Count > 0)
        {
            var size = queue.Count;

            for (int i = 0; i < size; i++)
            {
                var (node, length, color) = queue.Dequeue();
                if (result[node] == -1) result[node] = length;

                if (color != 1)
                {
                    foreach (int neighbor in redGraph[node])
                    {
                        if (!visited.Contains((neighbor, 1)))
                        {
                            visited.Add((neighbor, 1));
                            queue.Enqueue((neighbor, length + 1, 1));
                        }
                    }
                }

                if (color != 2)
                {
                    foreach (int neighbor in blueGraph[node])
                    {
                        if (!visited.Contains((neighbor, 2)))
                        {
                            visited.Add((neighbor, 2));
                            queue.Enqueue((neighbor, length + 1, 2));
                        }
                    }
                }
            }
        }

        return result;
    }

    public int FindCircleNum1(int[][] isConnected)
    {
        int result = 0;
        var visited = new bool[isConnected.Length];

        for (int i = 0; i < isConnected.Length; i++)
        {
            if (!visited[i])
            {
                result++;
                FindCircleNumDFS1(i, isConnected, visited);
            }
        }

        return result;
    }

    private void FindCircleNumDFS1(int node, int[][] isConnected, bool[] visited)
    {
        visited[node] = true;

        for (int i = 0; i < isConnected.Length; i++)
        {
            if (isConnected[node][i] == 1 && !visited[i])
            {
                FindCircleNumDFS1(i, isConnected, visited);
            }
        }
    }

    public double FindMedianSortedArrays(int[] nums1, int[] nums2)
    {
        var mergedArray = new int[nums1.Length + nums2.Length];
        var left = 0;
        var right = 0;
        var current = 0;

        while (left < nums1.Length || right < nums2.Length)
        {
            if (left == nums1.Length)
            {
                mergedArray[current] = nums2[right];
                right++;
                current++;
                continue;
            }

            if (right == nums2.Length)
            {
                mergedArray[current] = nums1[left];
                left++;
                current++;
                continue;
            }

            if (nums1[left] <= nums2[right])
            {
                mergedArray[current] = nums1[left];
                left++;
            }
            else
            {
                mergedArray[current] = nums2[right];
                right++;
            }

            current++;
        }

        var hasCenter = mergedArray.Length % 2 != 0;

        if (hasCenter)
        {
            return mergedArray[mergedArray.Length / 2];
        }
        else
        {
            return (double)(mergedArray[mergedArray.Length / 2 - 1] + mergedArray[mergedArray.Length / 2]) / 2;
        }
    }

    public ListNode AddTwoNumbers1(ListNode l1, ListNode l2)
    {
        var result = new ListNode();

        var l1Head = l1;
        var l2Head = l2;
        var resultHead = result;

        var extraNumber = 0;

        while (l1Head != null || l2Head != null)
        {
            var sum = (l1Head?.val ?? 0) + (l2Head?.val ?? 0) + extraNumber;

            extraNumber = sum >= 10 ? 1 : 0;

            resultHead.next = new ListNode(sum % 10);

            l1Head = l1Head?.next;
            l2Head = l2Head?.next;
            resultHead = resultHead.next;
        }

        if (extraNumber != 0)
        {
            resultHead.next = new ListNode(extraNumber);
        }

        return result.next;
    }

    public IList<string> LetterCasePermutation(string s)
    {
        var result = new List<string>();
        var subset = s.ToCharArray();
        LetterCasePermutationDfs(0, subset, result);
        return result;
    }

    private void LetterCasePermutationDfs(int index, Span<char> subset, List<string> result)
    {
        if (index >= subset.Length)
        {
            result.Add(subset.ToString());
            return;
        }

        LetterCasePermutationDfs(index + 1, subset, result);

        if (!char.IsDigit(subset[index]))
        {
            subset[index] = char.IsUpper(subset[index]) ? char.ToLower(subset[index]) : char.ToUpper(subset[index]);
            LetterCasePermutationDfs(index + 1, subset, result);
        }
    }

    public int Trap(int[] height)
    {
        var result = 0;

        int left = 0;
        int right = 0;

        while (right < height.Length)
        {
            if (left == right)
            {
                right++;
                continue;
            }

            if (height[right] > height[left])
            {
                left = right;
                right++;
                continue;
            }

            result += height[left] - height[right];

            right++;
        }

        return result;
    }

    public ListNode RemoveNthFromEnd(ListNode head, int n)
    {
        ListNode previous = null;
        ListNode current = head;

        ListNode next = null;

        while (current != null)
        {
            next = current.next;
            current.next = previous;
            previous = current;
            current = next;
        }

        current = previous;
        previous = null;

        int count = 0;

        while (current != null)
        {
            count++;

            next = current.next;
            if (count != n)
            {
                current.next = previous;
                previous = current;
            }
            current = next;
        }

        return previous;
    }

    public void ReorderList(ListNode head)
    {
        if (head == null) return;

        ListNode slow = head;
        ListNode fast = head;

        while (fast != null && fast.next != null)
        {
            slow = slow.next;
            fast = fast.next.next;
        }

        ListNode previous = null;
        ListNode current = slow;
        ListNode temp = null;

        while (current != null)
        {
            temp = current.next;
            current.next = previous;
            previous = current;
            current = temp;
        }

        ListNode first = head;
        ListNode second = previous;

        while (second.next != null)
        {
            temp = first.next;
            first.next = second;
            first = temp;

            temp = second.next;
            second.next = first;
            second = temp;
        }
    }

    public ListNode MergeTwoLists(ListNode list1, ListNode list2)
    {
        ListNode result = new ListNode(0);

        var head1 = list1;
        var head2 = list2;

        var head = result;

        while (head1 != null || head2 != null)
        {
            if ((head1?.val ?? int.MaxValue) <= (head2?.val ?? int.MaxValue))
            {
                head.next = new ListNode(head1.val);
                head1 = head1?.next;
            }
            else
            {
                head.next = new ListNode(head2.val);
                head2 = head2.next;
            }
            head = head.next;
        }

        return result.next;
    }

    public ListNode ReverseList(ListNode head)
    {
        ListNode prev = null;
        ListNode current = head;

        while (current != null)
        {
            ListNode next = current.next;

            current.next = prev;
            prev = current;

            current = next;
        }

        return prev;
    }

    public int Search(int[] nums, int target)
    {
        if (nums.Length == 0) return -1;
        if (nums.Length == 1) return target == nums[0] ? 0 : -1;

        int left = 0;
        int right = nums.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (nums[mid] == target)
            {
                return mid;
            }

            if (nums[left] <= nums[mid])
            {
                if (target > nums[mid] || target < nums[left])
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid;
                }
            }
            else
            {
                if (target < nums[right] || target > nums[right])
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
        }

        return -1;
    }

    public int FindMin1(int[] nums)
    {
        var left = 0;
        var right = nums.Length - 1;

        while (left < right)
        {
            var index = left + (right - left) / 2;

            if (nums[index] < nums[right])
            {
                right = index;
            }
            else
            {
                left = index + 1;
            }
        }

        return nums[left];
    }

    public string MinWindow(string s, string t)
    {
        var result = string.Empty;

        if (s.Length < t.Length) return result;

        var dict = new Dictionary<char, int>();

        foreach (char c in t)
        {
            dict[c] = 1;
        }

        var left = 0;
        var right = 0;

        while (right < s.Length)
        {
            while (!dict.ContainsKey(s[left]))
            {
                left++;
                if (dict.ContainsKey(s[left]))
                {
                    if (right < left) right = left + 1;
                    dict[s[left]]--;
                }
            }

            if (dict.ContainsKey(s[right]))
            {
                dict[s[right]]--;
            }

            right++;

            if (right - left >= t.Length && dict.Sum(x => x.Value) <= 0)
            {
                var substing = s.Substring(left, right - left);

                if (result.Length == 0 || substing.Length < result.Length) result = substing;

                dict[s[left]]++;
                left++;
            }
        }

        return result;
    }

    public int CharacterReplacement(string s, int k)
    {
        int result = 0;
        int[] freq = new int[26];

        int left = 0;
        int right = 0;

        while (right < s.Length)
        {
            freq[s[right] - 'A']++;

            int maxFrequemnt = freq.Max();

            if (right - left + 1 - maxFrequemnt <= k)
            {
                result = Math.Max(result, right - left + 1);
            }
            else
            {
                freq[s[left] - 'A']--;
                left++;
            }

            right++;
        }

        return result;
    }

    public int LengthOfLongestSubstring(string s)
    {
        int max = 0;

        int left = 0;
        int right = 0;

        HashSet<char> hashSet = new HashSet<char>(s.Length);

        while (right < s.Length)
        {
            while (hashSet.Contains(s[right]))
            {
                hashSet.Remove(s[left]);
                left++;
            }

            hashSet.Add(s[right]);

            right++;
            max = Math.Max(max, right - left);
        }

        return max;
    }

    public int MaxProfit(int[] prices)
    {
        int maxProfit = 0;

        int left = 0;
        int right = 0;

        while (right < prices.Length)
        {
            if (prices[left] == prices[right])
            {
                right++;
                continue;
            }

            if (prices[left] >= prices[right])
            {
                left = right;
                continue;
            }

            maxProfit = Math.Max(maxProfit, prices[right] - prices[left]);
            right++;
        }

        return maxProfit;
    }

    public int MaxArea(int[] heights)
    {
        int left = 0;
        int right = heights.Length - 1;

        int max = 0;

        while (left < right)
        {
            int sum = Math.Min(heights[left], heights[right]) * (right - left);

            max = Math.Max(max, sum);

            if (heights[left] <= heights[right]) left++;
            else right--;
        }

        return max;
    }

    public IList<IList<int>> ThreeSum(int[] nums)
    {
        for (int i = 1; i < nums.Length; i++)
        {
            int temp = nums[i];
            int j = i - 1;

            while (j >= 0 && temp < nums[j])
            {
                nums[j + 1] = nums[j];
                j--;
            }

            nums[j + 1] = temp;
        }

        List<IList<int>> result = new List<IList<int>>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (i > 0 && nums[i] == nums[i - 1]) continue;

            int left = i + 1;
            int right = nums.Length - 1;

            while (left < right)
            {
                var sum = nums[i] + nums[left] + nums[right];

                if (sum > 0)
                {
                    right--;
                    continue;
                }

                if (sum < 0)
                {
                    left++;
                    continue;
                }

                result.Add([nums[i], nums[left], nums[right]]);
                left++;
                right--;

                while (left < right && nums[left] == nums[left - 1])
                {
                    left++;
                }
            }
        }

        return result;
    }

    public int[] TwoSum(int[] numbers, int target)
    {
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right)
        {
            if (numbers[left] + numbers[right] == target)
            {
                return [left + 1, right + 1];
            }

            if (numbers[left] + numbers[right] > target)
            {
                right--;
            }
            else
            {
                left++;
            }
        }

        return [];
    }

    public int LongestConsecutive1(int[] nums)
    {
        if (nums.Length < 2) return nums.Length;

        var hashSet = new HashSet<int>(nums.Length);

        foreach (int num in nums)
        {
            hashSet.Add(num);
        }

        var result = 0;

        foreach (int num in hashSet)
        {
            var max = 1;

            var temp = num;
            while (hashSet.Contains(temp - 1))
            {
                max++;
                temp = hashSet.First(x => x == temp - 1);
            }

            if (max > result) result = max;
        }

        return result;
    }

    public int DiagonalSum(int[][] mat)
    {
        var sum = 0;

        for (int i = 0; i < mat.Length; i++)
        {
            sum += mat[i][i];

            if (mat.Length - 1 - i != i) sum += mat[i][mat.Length - 1 - i];
        }

        return sum;
    }

    private int DiagonalSumDFS(int[][] mat, int row, int col, int sum, bool isForward)
    {
        if (row < 0 || row > mat.Length - 1 || col < 0 || col > mat.Length - 1)
        {
            return sum;
        }

        var currentSum = sum + mat[row][col];

        if (isForward)
        {
            return DiagonalSumDFS(mat, ++row, ++col, currentSum, isForward);
        }
        else
        {
            return DiagonalSumDFS(mat, --row, ++col, currentSum, isForward);
        }
    }

    public bool CheckValid(int[][] matrix)
    {
        for (int row = 0; row < matrix.Length; row++)
        {
            bool[] visited = new bool[matrix.Length + 1];
            for (int col = 0; col < matrix[row].Length; col++)
            {
                if (visited[matrix[row][col]]) return false;
                visited[matrix[row][col]] = true;
            }
        }

        for (int col = 0; col < matrix.Length; col++)
        {
            bool[] visited = new bool[matrix.Length + 1];
            for (int row = 0; row < matrix[col].Length; row++)
            {
                if (visited[matrix[row][col]]) return false;
                visited[matrix[row][col]] = true;
            }
        }

        return true;
    }

    public bool IsValidSudoku(char[][] board)
    {
        var rows = 9;
        var cols = 9;
        var squares = 9;

        for (int row = 0; row < rows; row++)
        {
            HashSet<char> hashSet = new HashSet<char>(rows);
            for (int col = 0; col < cols; col++)
            {
                if (board[row][col] == '.') continue;
                if (hashSet.Contains(board[row][col])) return false;
                hashSet.Add(board[row][col]);
            }
        }

        for (int col = 0; col < cols; col++)
        {
            HashSet<char> hashSet = new HashSet<char>(cols);
            for (int row = 0; row < rows; row++)
            {
                if (board[row][col] == '.') continue;
                if (hashSet.Contains(board[row][col])) return false;
                hashSet.Add(board[row][col]);
            }
        }

        for (int square = 0; square < squares; square++)
        {
            HashSet<char> hashSet = new HashSet<char>(squares);

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int row = (square / 3) * 3 + i;
                    int col = (square % 3) * 3 + j;
                    if (board[row][col] == '.') continue;
                    if (hashSet.Contains(board[row][col])) return false;
                    hashSet.Add(board[row][col]);
                }
            }
        }

        return true;
    }

    public void Solve(char[][] board)
    {
        for (int i = 0; i < board.Length; i++)
        {
            for (int j = 0; j < board[i].Length; j++)
            {
                SolveDFS(board, i, j);
            }
        }
    }

    private void SolveDFS(char[][] board, int line, int index)
    {
        if (board[line][index] != 'X') return;
    }

    public int[] ProductExceptSelf(int[] nums)
    {
        int[] result = new int[nums.Length];

        for (int i = 0; i < result.Length; i++)
        {
            result[i] = 1;
        }

        for (int i = 1; i < nums.Length; i++)
        {
            result[i] = result[i - 1] * nums[i - 1];
        }

        int prefix = 1;

        for (int i = nums.Length - 1; i >= 0; i--)
        {
            result[i] *= prefix;
            prefix *= nums[i];
        }


        return result;
    }

    public List<string> Decode(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
        {
            return [];
        }
        var result = s.Split(";");
        return [.. result];
    }

    public int LongestIncreasingPath(int[][] matrix)
    {
        var longestIncreasingPath = 0;
        var cache = new int[matrix.Length][];

        for (int i = 0; i < cache.Length; i++)
        {
            cache[i] = new int[matrix[0].Length];
        }

        for (var i = 0; i < matrix.Length; i++)
        {
            for (var j = 0; j < matrix[i].Length; j++)
            {
                var pathLength = LongestIncreasingPathRecurse(matrix, cache, i, j, -1, 0);
                longestIncreasingPath = Math.Max(longestIncreasingPath, pathLength);
            }
        }

        return longestIncreasingPath;
    }

    private int LongestIncreasingPathRecurse(int[][] matrix, int[][] cache, int lineNum, int index, int previousValue, int sum)
    {
        if (lineNum < 0 ||
            lineNum > matrix.Length - 1 ||
            index < 0 ||
            index > matrix[lineNum].Length - 1 ||
            previousValue >= matrix[lineNum][index])
        {
            return 0;
        }

        if (cache[lineNum][index] != 0)
        {
            return cache[lineNum][index];
        }

        var top = LongestIncreasingPathRecurse(
            matrix,
            cache,
            lineNum - 1,
            index,
            matrix[lineNum][index],
            sum + 1);

        var right = LongestIncreasingPathRecurse(
            matrix,
            cache,
            lineNum,
            index + 1,
            matrix[lineNum][index],
            sum + 1);

        var bottom = LongestIncreasingPathRecurse(
            matrix,
            cache,
            lineNum + 1,
            index,
            matrix[lineNum][index],
            sum + 1);

        var left = LongestIncreasingPathRecurse(
            matrix,
            cache,
            lineNum,
            index - 1,
            matrix[lineNum][index],
            sum + 1);

        int max = 1 + Math.Max(Math.Max(left, right), Math.Max(bottom, top));

        cache[lineNum][index] = max;

        return max;
    }

    public int[] FindOrder(int numCourses, int[][] prerequisites)
    {
        if (numCourses == 0) return [];

        var graph = new List<int>[numCourses];
        var state = new int[numCourses];

        for (int i = 0; i < graph.Length; i++)
        {
            graph[i] = [];
        }

        foreach (var prerequisite in prerequisites)
        {
            graph[prerequisite[1]].Add(prerequisite[0]);
        }

        var result = new List<int>(numCourses);

        for (int i = 0; i < graph.Length; i++)
        {
            if (FindOrderHasCycle(i, state, graph, result)) return [];
        }

        for (int i = 0; i < result.Count / 2; i++)
        {
            int temp = result[i];
            result[i] = result[result.Count - 1 - i];
            result[result.Count - 1 - i] = temp;
        }

        return [.. result];
    }

    private bool FindOrderHasCycle(int numCourse, int[] state, List<int>[] graph, List<int> order)
    {
        if (state[numCourse] == 1) return true;
        if (state[numCourse] == 2) return false;

        state[numCourse] = 1;

        foreach (int neighbor in graph[numCourse])
        {
            if (FindOrderHasCycle(neighbor, state, graph, order)) return true;
        }

        state[numCourse] = 2;
        order.Add(numCourse);

        return false;
    }

    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        if (numCourses == 0) return true;

        var graph = new List<int>[numCourses];
        var state = new int[numCourses];

        for (int i = 0; i < graph.Length; i++)
        {
            graph[i] = [];
        }

        foreach (var prerequisite in prerequisites)
        {
            graph[prerequisite[1]].Add(prerequisite[0]);
        }

        for (int i = 0; i < numCourses; i++)
        {
            if (CanFinishHasCycle(i, state, graph)) return false;
        }

        return true;
    }

    private bool CanFinishHasCycle(int numCourse, int[] state, List<int>[] graph)
    {
        if (state[numCourse] == 1) return true;
        if (state[numCourse] == 2) return false;

        state[numCourse] = 1;

        foreach (int neighbor in graph[numCourse])
        {
            if (CanFinishHasCycle(neighbor, state, graph)) return true;
        }

        state[numCourse] = 2;

        return false;
    }

    public int[] TopKFrequent(int[] nums, int k)
    {
        var dict = new Dictionary<int, int>();

        foreach (var n in nums)
        {
            if (dict.ContainsKey(n))
            {
                dict[n]++;
            }
            else
            {
                dict.Add(n, 1);
            }
        }

        dict = dict.OrderByDescending(x => x.Value).ToDictionary();

        var result = new int[k];
        for (int i = 0; i < k; i++)
        {
            result[i] = dict.Keys.ElementAt(i);
        }

        return result;
    }

    public List<IList<string>> GroupAnagrams(string[] strs)
    {
        IDictionary<string, IList<string>> result = new Dictionary<string, IList<string>>();

        foreach (string str in strs)
        {
            int[] letters = new int[26];

            foreach (char c in str)
            {
                letters[c - 'a']++;
            }

            string s = string.Join(",", letters);

            if (result.ContainsKey(s))
            {
                result[s].Add(str);
            }
            else
            {
                result.Add(str, new List<string> { str });
            }
        }

        return result.Values.ToList();
    }

    public int[] Decrypt(int[] code, int k)
    {
        bool isAsc = k > 0;
        int[] result = new int[code.Length];

        if (k == 0) return result;

        for (int i = 0; i < code.Length; i++)
        {
            int sum = 0;

            var size = Math.Abs(k);

            if (isAsc)
            {
                int step = i + 1;
                for (int j = 0; j < size; j++)
                {
                    if (step > code.Length - 1) step = 0;
                    sum += code[step];
                    step++;
                }
            }
            else
            {
                int step = i - 1;
                for (int j = 0; j < size; j++)
                {
                    if (step < 0) step = code.Length - 1;
                    sum += code[step];
                    step--;
                }
            }

            result[i] = sum;
        }

        return result;
    }

    private const string GOLD_MEDAL = "Gold Medal";
    private const string SILVER_MEDAL = "Silver Medal";
    private const string BRONZE_MEDAL = "Bronze Medal";

    public string[] FindRelativeRanks(int[] score)
    {
        var result = new string[score.Length];
        var sortedScores = new int[score.Length];

        Array.Copy(score, sortedScores, score.Length);

        for (int i = 1; i < sortedScores.Length; i++)
        {
            var temp = sortedScores[i];
            var j = i - 1;

            while (j >= 0 && sortedScores[j] < temp)
            {
                sortedScores[j + 1] = sortedScores[j];
                j--;
            }

            sortedScores[j + 1] = temp;
        }

        var dict = new Dictionary<int, int>(sortedScores.Length);
        for (int i = 0; i < sortedScores.Length; i++)
        {
            dict.Add(sortedScores[i], i + 1);
        }

        for (int i = 0; i < score.Length; i++)
        {
            var value = dict[score[i]];

            if (value == 1) result[i] = GOLD_MEDAL;
            else if (value == 2) result[i] = SILVER_MEDAL;
            else if (value == 3) result[i] = BRONZE_MEDAL;
            else result[i] = value.ToString();
        }

        return result;
    }
    public class MinStack
    {
        private Stack<int> _main;
        private Stack<int> _mins;

        public MinStack()
        {
            _main = new Stack<int>();
            _mins = new Stack<int>();
        }

        public void Push(int val)
        {
            if (_mins.Count > 0)
            {
                _mins.Push(Math.Min(GetMin(), val));
            }
            else
            {
                _mins.Push(val);
            }

            _main.Push(val);
        }

        public void Pop()
        {
            _main.Pop();
            _mins.Pop();
        }

        public int Top()
        {
            return _main.Peek();
        }

        public int GetMin()
        {
            return _mins.Peek();
        }
    }

    public int DayOfYear(string date)
    {
        return DateTime.Parse(date).DayOfYear;
    }

    public int MaxDistinct(string s)
    {
        var hashSet = new HashSet<char>(s.ToCharArray());
        return hashSet.Count;
    }

    public int MaxFreqSum(string s)
    {
        var vowels = new Dictionary<char, int>
        {
            {'a', 0 },
            {'e', 0 },
            {'i', 0 },
            {'o', 0 },
            {'u', 0 }
        };

        var consonants = new Dictionary<char, int>();

        foreach (char c in s)
        {
            if (vowels.ContainsKey(c))
            {
                vowels[c]++;
            }
            else
            {
                if (consonants.ContainsKey(c))
                {
                    consonants[c]++;
                }
                else
                {
                    consonants.Add(c, 1);
                }
            }
        }

        var result = 0;

        if (vowels.Values.Count > 0) result += vowels.Values.Max();
        if (consonants.Values.Count > 0) result += consonants.Values.Max();

        return result;
    }

    public string ReversePrefix(string word, char ch)
    {
        var charArray = word.ToCharArray();

        int left = 0;
        int right = 0;

        while (right < charArray.Length)
        {
            if (charArray[right] == ch)
            {
                right++;
                break;
            }
            right++;
        }

        if (right >= charArray.Length)
        {
            return word;
        }

        while (left <= right)
        {
            var temp = charArray[left];
            charArray[left] = charArray[right];
            charArray[right] = temp;

            left++;
            right--;
        }

        return new string(charArray.ToArray());
    }


    public bool DetectCapitalUse(string word)
    {
        if (word.Length == 1) return true;

        bool isUpperCase = char.IsUpper(word[1]);

        if (isUpperCase)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (char.IsLower(word[i])) return false;
            }
        }
        else
        {
            for (int i = 1; i < word.Length; i++)
            {
                if (char.IsUpper(word[i])) return false;
            }
        }

        return true;
    }

    public string AddStrings(string num1, string num2)
    {
        return (BigInteger.Parse(num1) + BigInteger.Parse(num2)).ToString();
    }

    public IList<int> LargestValues(TreeNode root)
    {
        if (root == null) return [];

        var result = new List<int>();
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var maxValue = int.MinValue;
            var size = queue.Count;

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();

                if (node.val > maxValue)
                {
                    maxValue = node.val;
                }

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }

            result.Add(maxValue);
        }

        return result;
    }

    public int[] FindMode(TreeNode root)
    {
        if (root == null) return [];
        if (root.left == null && root.right == null) return [root.val];

        IDictionary<int, int> modes = new Dictionary<int, int>();
        FindModeDFS(root, modes);

        modes = modes.OrderByDescending(x => x.Value).ToDictionary(g => g.Key, g => g.Value);

        var maxValue = modes.First();

        var result = new List<int>();

        foreach (var pair in modes)
        {
            if (pair.Value < maxValue.Value)
            {
                break;
            }

            result.Add(pair.Key);
        }

        return result.ToArray();
    }

    private void FindModeDFS(TreeNode node, IDictionary<int, int> modes)
    {
        if (node == null) return;

        if (!modes.ContainsKey(node.val))
        {
            modes.Add(node.val, 1);
        }
        else
        {
            modes[node.val]++;
        }

        FindModeDFS(node.left, modes);
        FindModeDFS(node.right, modes);
    }

    public int HeightChecker1(int[] heights)
    {
        var result = 0;

        for (int i = 1; i < heights.Length; i++)
        {
            var temp = heights[i];
            int j = i - 1;

            if (heights[j] > temp) result++;

            while (j >= 0 && heights[j] > temp)
            {
                heights[j + 1] = heights[j];
                j--;
            }

            heights[j + 1] = temp;
        }

        return result;
    }

    public int[] CountBits(int n)
    {
        int[] result = new int[n + 1];

        for (int i = 1; i <= n; i++)
        {
            result[i] = result[i >> 1] + i % 2;
        }

        return result;
    }

    public string[] UncommonFromSentences(string s1, string s2)
    {
        var dict = new Dictionary<string, int>();

        foreach (string s in s1.Split(" "))
        {
            if (dict.ContainsKey(s)) dict[s]++;
            else dict.Add(s, 1);
        }

        foreach (string s in s2.Split(" "))
        {
            if (dict.ContainsKey(s)) dict[s]++;
            else dict.Add(s, 1);
        }

        var result = new List<string>();

        foreach (var pair in dict)
        {
            if (pair.Value == 1) result.Add(pair.Key);
        }

        return result.ToArray();
    }

    public int TitleToNumber(string columnTitle)
    {
        var columnNumber = 0;

        for (int i = 0; i < columnTitle.Length; i++)
        {
            columnNumber = columnNumber * 26 + (columnTitle[i] - 'A' + 1);
        }

        return columnNumber;
    }

    public int SumNumbers(TreeNode root)
    {
        if (root == null) return 0;
        return SumNumbersDFS(root, "");
    }

    private int SumNumbersDFS(TreeNode root, string number)
    {
        number += root.val;
        if (root.left == null && root.right == null)
            return int.Parse(number);

        var left = 0;
        var right = 0;

        if (root.left != null)
            left = SumNumbersDFS(root.left, number);

        if (root.right != null)
            right = SumNumbersDFS(root.right, number);

        return left + right;
    }

    public string ReverseOnlyLetters(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        var charArray = new char[s.Length];

        while (left < right)
        {
            if (!char.IsLetter(s[left]))
            {
                charArray[left] = s[left];
                left++;
                continue;
            }

            if (!char.IsLetter(s[right]))
            {
                charArray[right] = s[right];
                right--;
                continue;
            }

            charArray[left] = s[right];
            charArray[right] = s[left];

            left++;
            right--;
        }

        return new string(charArray);
    }

    public ListNode MiddleNode(ListNode head)
    {
        ListNode slow = head;
        ListNode fast = head;

        while (fast?.next != null)
        {
            slow = slow?.next;
            fast = fast?.next?.next;
        }

        return slow;
    }

    public bool IsSubsequence(string s, string t)
    {
        if (s.Length == 0) return true;
        if (t.Length == 0) return false;

        var left = 0;
        var right = 0;

        while (right < t.Length)
        {
            if (s[left] == t[right])
            {
                left++;
            }

            right++;

            if (left == s.Length)
            {
                return true;
            }
        }

        return false;
    }

    public IList<IList<int>> LevelOrder(Node root)
    {
        if (root == null) return [];

        var result = new List<IList<int>>();
        var queue = new Queue<Node>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var size = queue.Count;
            var levelNodes = new List<int>();

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();
                levelNodes.Add(node.val);

                if (node.children != null)
                {
                    foreach (var child in node.children)
                    {
                        queue.Enqueue(child);
                    }
                }
            }

            result.Add(levelNodes);
        }

        return result;
    }

    public int ReverseBits(int n)
    {
        int result = 0;
        for (int i = 0; i < 32; i++)
        {
            result <<= 1;
            result = result | (n & 1);
            n >>= 1;
        }
        return result;
    }

    public IList<int> RightSideView(TreeNode root)
    {
        if (root == null) return [];

        var result = new List<int>();
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var size = queue.Count;

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();

                if (i == size - 1) result.Add(node.val);

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }
        }

        return result;
    }

    public IList<IList<int>> LevelOrderBottom(TreeNode root)
    {
        if (root == null) return [];

        var result = new List<IList<int>>();
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var size = queue.Count;
            var levelNodes = new int[size];

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();
                levelNodes[i] = node.val;

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }

            result.Insert(0, levelNodes);
        }

        return result;
    }

    public IList<IList<int>> ZigzagLevelOrder(TreeNode root)
    {
        if (root == null) return [];

        var result = new List<IList<int>>();
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        int level = 0;

        while (queue.Count > 0)
        {
            ++level;

            var size = queue.Count;
            var levelNodes = new int[size];

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();
                var pasteIndex = level % 2 != 0 ? i : size - i - 1;

                levelNodes[pasteIndex] = node.val;

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }

            result.Add(levelNodes);
        }

        return result;
    }

    public int FindCenter(int[][] edges)
    {
        IDictionary<int, int> dict = new Dictionary<int, int>();

        foreach (int[] edge in edges)
        {
            foreach (int i in edge)
            {
                if (dict.ContainsKey(i))
                {
                    dict[i]++;
                }
                else
                {
                    dict.Add(i, 1);
                }
            }
        }

        int result = -1;
        int maxCountOfConnections = 0;

        foreach (var pair in dict)
        {
            if (pair.Value > maxCountOfConnections)
            {
                maxCountOfConnections = pair.Value;
                result = pair.Key;
            }
        }

        return result;
    }

    public bool CheckTree(TreeNode root)
    {
        if (root == null) return false;

        if (root.val == root.left?.val + root.right?.val) return true;

        return CheckTree(root.left) || CheckTree(root.right);
    }

    public TreeNode SearchBST(TreeNode root, int val)
    {
        if (root == null) return null;
        if (root.val == val) return root;

        var left = SearchBST(root.left, val);
        if (left != null) return left;

        var right = SearchBST(root.right, val);
        if (right != null) return right;

        return null;
    }

    public int CountNodes(TreeNode root)
    {
        if (root == null) return 0;
        if (root.left == null && root.right == null) return 1;

        var result = 0;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            result++;

            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        return result;
    }


    public bool BackspaceCompare(string s, string t)
    {
        var sStack = new Stack<char>();
        var tStack = new Stack<char>();

        foreach (char c in s)
        {
            if (c == '#')
            {
                if (sStack.Count() > 0) sStack.Pop();
            }
            else
            {
                sStack.Push(c);
            }
        }

        foreach (char c in t)
        {
            if (c == '#')
            {
                if (tStack.Count() > 0) tStack.Pop();
            }
            else
            {
                tStack.Push(c);
            }
        }

        if (sStack.Count() != tStack.Count())
        {
            return false;
        }

        while (sStack.Count() > 0)
        {
            if (sStack.Pop() != tStack.Pop()) return false;
        }

        return true;
    }

    public string ClearDigits(string s)
    {
        var stack = new Stack<char>();

        foreach (char letter in s)
        {
            if (char.IsDigit(letter))
            {
                if (stack.Count > 0)
                {
                    stack.Pop();
                }
            }
            else
            {
                stack.Push(letter);
            }
        }

        var charArray = new char[stack.Count];
        var stackSize = stack.Count;

        for (int i = 0; i < stackSize; i++)
        {
            charArray[charArray.Length - i - 1] = stack.Pop();
        }

        return new string(charArray);
    }

    public int[][] FlipAndInvertImage(int[][] image)
    {
        var rowSize = image[0].Length - 1;

        for (int i = 0; i < image.Length; i++)
        {
            var left = 0;
            var right = rowSize;

            while (left <= right)
            {
                var temp = image[i][left];
                image[i][left] = image[i][right] == 0 ? 1 : 0;
                image[i][right] = temp == 0 ? 1 : 0;

                left++;
                right--;
            }
        }

        return image;
    }

    public int NumJewelsInStones(string jewels, string stones)
    {
        var hashSet = new HashSet<char>(jewels);

        var result = 0;

        foreach (char s in stones)
        {
            if (hashSet.Contains(s))
            {
                result++;
            }
        }

        return result;
    }

    public string RestoreString(string s, int[] indices)
    {
        Span<char> result = stackalloc char[s.Length];

        for (int i = 0; i < s.Length; i++)
        {
            result[indices[i]] = s[i];
        }

        return result.ToString();
    }

    public string ToLowerCase(string s)
    {
        var array = s.ToCharArray();

        for (int i = 0; i < array.Length; i++)
        {
            if (!char.IsLower(array[i]))
            {
                array[i] = char.ToLower(array[i]);
            }
        }

        return new string(array);
    }

    /*    public int SumRootToLeaf(TreeNode root)
        {
            var result = 0;
            var strs = new List<string>();
            SumRootToLeafDFS(root, "", strs);

            foreach (var str in strs)
            {
                result += Convert.ToInt32(str, 2);
            }

            return result;
        }*/

    private void SumRootToLeafDFS(TreeNode root, string current, IList<string> strs)
    {
        current += root.val;

        if (root.left == null && root.right == null)
        {
            strs.Add(current);
            return;
        }

        if (root.left != null)
        {
            SumRootToLeafDFS(root.left, current, strs);
        }

        if (root.right != null)
        {
            SumRootToLeafDFS(root.right, current, strs);

        }
    }

    public bool IsUnivalTree(TreeNode root)
    {
        if (root == null) return false;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();

            if (node.val != root.val)
            {
                return false;
            }

            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        return true;
    }

    public int RangeSumBST(TreeNode root, int low, int high)
    {
        if (root == null) return 0;
        var result = 0;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();

            if (node.val >= low && node.val <= high)
            {
                result += node.val;
            }

            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        return result;
    }

    public TreeNode IncreasingBST(TreeNode root)
    {
        if (root == null) return null;
        var result = new TreeNode();
        IncreasingBSTDFS(root, result);

        return result.right;
    }

    private TreeNode IncreasingBSTDFS(TreeNode root, TreeNode node)
    {
        if (root == null) return node;

        node = IncreasingBSTDFS(root.left, node);

        node.right = new TreeNode(root.val);
        node = node.right;

        node = IncreasingBSTDFS(root.right, node);

        return node;
    }

    public bool LeafSimilar(TreeNode root1, TreeNode root2)
    {
        if (root1 == null || root2 == null) return false;

        var stack1 = new Stack<int>();
        var stack2 = new Stack<int>();

        LeafSimilarDFS(root1, stack1);
        LeafSimilarDFS(root2, stack2);

        if (stack1.Count != stack2.Count) return false;

        while (stack1.Count > 0)
        {
            if (stack1.Pop() != stack2.Pop()) return false;
        }

        return true;
    }

    private void LeafSimilarDFS(TreeNode node, Stack<int> stack)
    {
        if (node == null) return;

        if (node.left == null && node.right == null)
        {
            stack.Push(node.val);
            return;
        }

        LeafSimilarDFS(node.left, stack);
        LeafSimilarDFS(node.right, stack);
    }

    public int[][] FloodFill(int[][] image, int sr, int sc, int color)
    {
        var startColor = image[sr][sc];
        if (startColor != color)
        {
            FloodFillRecursion(image, sr, sc, startColor, color);
        }

        return image;
    }

    private void FloodFillRecursion(int[][] image, int sr, int sc, int color, int newColor)
    {
        if (sr < 0 || sr > image.Length - 1) return;
        if (sc < 0 || sc > image[sr].Length - 1) return;

        if (image[sr][sc] != color || image[sr][sc] == newColor) return;

        image[sr][sc] = newColor;

        FloodFillRecursion(image, sr + 1, sc, color, newColor);
        FloodFillRecursion(image, sr - 1, sc, color, newColor);
        FloodFillRecursion(image, sr, sc + 1, color, newColor);
        FloodFillRecursion(image, sr, sc - 1, color, newColor);
    }

    public string DefangIPaddr(string address)
    {
        return address.Replace(".", "[.]");
    }

    public IList<string> BuildArray(int[] target, int n)
    {
        var result = new List<string>();
        var step = 1;
        var targetStep = 0;

        var push = "Push";
        var pop = "Pop";

        while (step <= n && targetStep < target.Length)
        {
            if (target[targetStep] > step)
            {
                result.Add(push);
                result.Add(pop);
            }
            else if (target[targetStep] == step)
            {
                result.Add(push);
                targetStep++;
            }

            step++;
        }

        return result;
    }

    public IList<string> SummaryRanges(int[] nums)
    {
        var result = new List<string>();
        if (nums.Length == 0) return result;
        if (nums.Length == 1)
        {
            result.Add(nums[0].ToString());
            return result;
        }

        var lastIndex = 0;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i - 1] + 1 != nums[i])
            {
                if (lastIndex < i - 1) result.Add($"{nums[lastIndex]}->{nums[i - 1]}");
                if (lastIndex == i - 1) result.Add($"{nums[lastIndex]}");
                lastIndex = i;
            }

            if (i == nums.Length - 1)
            {
                if (lastIndex < i) result.Add($"{nums[lastIndex]}->{nums[i]}");
                if (lastIndex == i) result.Add($"{nums[lastIndex]}");
            }
        }

        return result;
    }

    public int IslandPerimeter(int[][] grid)
    {
        var perimeter = 0;

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == 1)
                {
                    if (j > 0 && grid[i][j - 1] == 0 || j == 0) perimeter++;
                    if (i > 0 && grid[i - 1][j] == 0 || i == 0) perimeter++;
                    if (j < grid[i].Length - 1 && grid[i][j + 1] == 0 || j == grid[i].Length - 1) perimeter++;
                    if (i < grid.Length - 1 && grid[i + 1][j] == 0 || i == grid.Length - 1) perimeter++;
                }
            }
        }

        return perimeter;
    }

    public IList<IList<int>> PathSum(TreeNode root, int targetSum)
    {
        var result = new List<IList<int>>();
        if (root == null) return result;

        PathSumDFS(root, targetSum, result, 0, []);
        return result;
    }

    private void PathSumDFS(TreeNode node, int targetSum, IList<IList<int>> pathes, int sum, List<int> currentPath)
    {
        if (node == null) return;

        currentPath.Add(node.val);

        if (node.left == null && node.right == null)
        {
            if (sum + node.val == targetSum)
            {
                pathes.Add(currentPath.ToArray());
            }
        }
        else
        {
            PathSumDFS(node.left, targetSum, pathes, sum + node.val, currentPath);
            PathSumDFS(node.right, targetSum, pathes, sum + node.val, currentPath);
        }

        currentPath.RemoveAt(currentPath.Count - 1);
    }

    public string ReverseWords1(string s)
    {
        var charArray = s.ToCharArray();

        var left = 0;
        var mid = 0;
        var right = 0;

        while (right < charArray.Length)
        {
            if (charArray[right] == ' ' || right == charArray.Length - 1)
            {
                mid = right;

                if (right != charArray.Length - 1)
                {
                    mid -= 1;
                }

                while (left < mid)
                {
                    var temp = charArray[left];
                    charArray[left] = charArray[mid];
                    charArray[mid] = temp;

                    left++;
                    mid--;
                }

                left = right + 1;
                mid = right + 1;
            }

            right++;
        }

        return new string(charArray);
    }

    public char FindTheDifference(string s, string t)
    {
        int result = 0;

        foreach (char c in s)
            result ^= c;

        foreach (char c in t)
            result ^= c;

        return (char)result;
    }

    public bool IsSubtree(TreeNode root, TreeNode subRoot)
    {
        if (root == null || subRoot == null) return false;
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();

            if (node.val == subRoot.val &&
                node.left?.val == subRoot.left?.val &&
                node.right?.val == subRoot.right?.val &&
                (node.left?.left?.val == subRoot.left?.left?.val &&
                node.left?.right?.val == subRoot.left?.right?.val &&
                node.right?.left?.val == subRoot.right?.left?.val &&
                node.right?.right?.val == subRoot.right?.right?.val))
            {
                return true;
            }

            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        return false;
    }


    public int FindSecondMinimumValue(TreeNode root)
    {
        if (root == null) return -1;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        int min = root.val;
        int? secondMin = null;

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();

            if (node.val < min)
            {
                min = node.val;
            }

            if (node.val > min && !secondMin.HasValue)
            {
                secondMin = node.val;
            }

            if (node.val > min && node.val < secondMin.Value)
            {
                secondMin = node.val;
            }

            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        return secondMin ?? -1;
    }

    public bool FindTarget(TreeNode root, int k)
    {
        if (root == null) return false;

        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        var hashSet = new HashSet<int>();

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();

            if (hashSet.Contains(node.val))
            {
                return true;
            }

            hashSet.Add(k - node.val);
            if (node.left != null) queue.Enqueue(node.left);
            if (node.right != null) queue.Enqueue(node.right);
        }

        return false;
    }

    public IList<double> AverageOfLevels(TreeNode root)
    {
        if (root == null) return null;

        var result = new List<double>();
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            double sum = 0;
            var size = queue.Count;

            for (int i = 0; i < size; i++)
            {
                var node = queue.Dequeue();
                sum += node.val;

                if (node.left != null) queue.Enqueue(node.left);
                if (node.right != null) queue.Enqueue(node.right);
            }

            result.Add(sum / size);
        }

        return result;
    }

    public int GetMinimumDifference1(TreeNode root)
    {
        if (root?.left == null && root?.right == null) return int.MaxValue;

        var left = Math.Abs(root.val - root?.left?.val ?? int.MaxValue);
        var right = Math.Abs(root.val - root?.right?.val ?? int.MaxValue);
        return Math.Min(Math.Min(left, right), Math.Min(GetMinimumDifference1(root.left), GetMinimumDifference1(root.right)));
    }

    public int SumOfLeftLeaves(TreeNode root)
    {
        if (root == null) return 0;

        if (root.left != null && root.left.left == null && root.left.right == null)
        {
            return root.left.val + SumOfLeftLeaves(root.right);
        }
        else
        {
            return SumOfLeftLeaves(root.left) + SumOfLeftLeaves(root.right);
        }
    }

    private int SumOfLeftLeavesDFS(TreeNode node)
    {
        if (node == null) return 0;

        if (node.left != null && node.left.left == null && node.left.right == null)
        {
            return node.left.val + SumOfLeftLeavesDFS(node.right);
        }
        else
        {
            return SumOfLeftLeavesDFS(node.left) + SumOfLeftLeavesDFS(node.right);
        }
    }

    public TreeNode MergeTrees(TreeNode root1, TreeNode root2)
    {
        if (root1 == null) return root2;
        if (root2 == null) return root1;

        var result = new TreeNode(root1.val + root2.val);

        result.left = MergeTrees(root1.left, root2.left);
        result.right = MergeTrees(root1.right, root2.right);

        return result;
    }

    public IList<int> Postorder(Node root)
    {
        var result = new List<int>();
        PostorderDFS(root, result);
        return result;
    }

    public void PostorderDFS(Node root, IList<int> nodes)
    {
        if (root == null) return;

        if (root.children == null)
        {
            nodes.Add(root.val);
            return;
        }

        foreach (var node in root.children)
        {
            PostorderDFS(node, nodes);
        }

        nodes.Add(root.val);
    }

    public int MaxDepth(Node root)
    {
        if (root == null) return 0;
        if (root.children == null) return 1;

        var max = 1;

        foreach (var child in root.children)
        {
            max = Math.Max(max, MaxDepth(child) + 1);
        }

        return max;
    }

    public IList<int> Preorder(Node root)
    {
        var result = new List<int>();
        PreorderDFS(root, result);
        return result;
    }

    private void PreorderDFS(Node root, List<int> nodes)
    {
        if (root == null) return;

        nodes.Add(root.val);

        if (root.children == null) return;

        foreach (var node in root.children)
        {
            PreorderDFS(node, nodes);
        }
    }

    public IList<int> PostorderTraversal(TreeNode root)
    {
        if (root == null) return [];
        var result = new List<int>();

        PostorderTraversalDFS(root, result);
        return result;
    }

    private void PostorderTraversalDFS(TreeNode root, IList<int> values)
    {
        if (root == null) return;

        if (root.left != null)
        {
            PostorderTraversalDFS(root.left, values);
        }

        if (root.right != null)
        {
            PostorderTraversalDFS(root.right, values);
        }

        values.Add(root.val);
    }

    public IList<string> FizzBuzz(int n)
    {
        var result = new List<string>();
        var sb = new StringBuilder();

        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0)
            {
                sb.Append("Fizz");
            }

            if (i % 5 == 0)
            {
                sb.Append("Buzz");
            }

            if (i % 3 != 0 && i % 5 != 0)
            {
                sb.Append(i);
            }

            result.Add(sb.ToString());
            sb.Clear();
        }

        return result;
    }


    public IList<string> BinaryTreePaths(TreeNode root)
    {
        var result = new List<string>();
        BinaryTreePaths(root, "", result);
        return result;
    }

    private void BinaryTreePaths(TreeNode node, string path, IList<string> pathes)
    {
        if (node == null) return;

        path += node.val;

        if (node.left == null && node.right == null)
        {
            pathes.Add(path);
        }
        else
        {
            path += "->";
            BinaryTreePaths(node.left, path, pathes);
            BinaryTreePaths(node.right, path, pathes);
        }
    }

    public string ReverseVowels1(string s)
    {
        if (s.Length < 2)
        {
            return s;
        }

        var hashSet = new HashSet<char>
        {
            'a', 'e', 'i', 'o', 'u', 'y'
        };

        var left = 0;
        var right = s.Length - 1;

        Span<char> result = stackalloc char[s.Length];
        s.CopyTo(result);

        while (left < right)
        {
            if (hashSet.Contains(char.ToLower(result[left])) && hashSet.Contains(char.ToLower(result[right])))
            {
                var temp = result[left];
                result[left] = result[right];
                result[right] = temp;
                right--;
                left++;
            }
            else if (hashSet.Contains(char.ToLower(result[left])) && !hashSet.Contains(char.ToLower(result[right])))
            {
                right--;
            }
            else if (!hashSet.Contains(char.ToLower(result[left])) && hashSet.Contains(char.ToLower(result[right])))
            {
                left++;
            }
            else
            {
                left++;
                right--;
            }

        }

        return result.ToString();
    }

    public void MoveZeroes(int[] nums)
    {
        var left = 0;
        var right = 0;

        while (left < nums.Length && right < nums.Length)
        {
            if (nums[left] == 0 && nums[right] == 0)
            {
                right++;
            }
            else if (nums[left] == 0)
            {
                var temp = nums[left];
                nums[left] = nums[right];
                nums[right] = temp;

                left++;
                right++;
            }
            else
            {
                left++;
            }
        }
    }

    public int[] Intersect(int[] nums1, int[] nums2)
    {
        var result = new List<int>();
        var dict = new Dictionary<int, int>();

        foreach (var x in nums1)
        {
            if (dict.ContainsKey(x))
            {
                dict[x]++;
            }
            else
            {
                dict.Add(x, 1);
            }
        }

        foreach (var x in nums2)
        {
            if (dict.ContainsKey(x) && dict[x] > 0)
            {
                result.Add(x);
                dict[x]--;
            }
        }

        return result.ToArray();
    }

    public int FirstBadVersion(int n)
    {
        var left = 0;
        var right = n;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (IsBadVersion(mid))
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return right;
    }

    private bool IsBadVersion(int n)
    {
        return n == 4;
    }

    public bool IsBalanced(TreeNode root)
    {
        return CheckBalance(root) != -1;
    }

    private int CheckBalance(TreeNode node)
    {
        if (node == null) return 0;

        int left = CheckBalance(node.left);
        if (left == -1) return -1;

        int right = CheckBalance(node.right);
        if (right == -1) return -1;

        if (Math.Abs(left - right) > 1) return -1;

        return Math.Max(left, right) + 1;
    }

    public bool IsPalindrome(ListNode head)
    {
        if (head == null) return false;
        if (head.next == null) return true;

        ListNode left = head;
        ListNode right = head;

        while (right != null && right.next != null)
        {
            left = left.next;
            right = right.next?.next;
        }

        ListNode current = left;
        ListNode prev = null;

        while (current != null)
        {
            var next = current.next;
            current.next = prev;
            prev = current;
            current = next;
        }

        left = head;
        right = prev;

        while (right != null)
        {
            if (left?.val != right?.val)
            {
                return false;
            }

            left = left.next;
            right = right.next;
        }

        return true;
    }

    public ListNode GetIntersectionNode(ListNode headA, ListNode headB)
    {
        ListNode pA = headA;
        ListNode pB = headB;

        while (pA != pB)
        {
            pA = (pA == null) ? headB : pA.next;
            pB = (pB == null) ? headA : pB.next;
        }

        return pA;
    }

    private ListNode ReverseNode(ListNode node)
    {
        ListNode prev = null;
        var current = node;

        while (current != null)
        {
            var temp = current.next;
            current.next = prev;
            prev = current;
            current = temp;
        }

        return prev;
    }

    public IList<int> PreorderTraversal(TreeNode root)
    {
        var result = new List<int>();
        if (root == null)
        {
            return result;
        }


        result.Add(root.val);
        result.AddRange(PreorderTraversal(root.left));
        result.AddRange(PreorderTraversal(root.right));

        return result;
    }

    public IList<int> GetRow(int rowIndex)
    {
        if (rowIndex == 0)
        {
            return [1];
        }

        if (rowIndex == 1)
        {
            return [1, 1];
        }

        var result = new int[rowIndex];
        result[0] = 1;
        result[1] = 1;

        for (int i = 2; i < rowIndex; i++)
        {
            var temp = new List<int>();
            temp.Add(1);

            for (int j = 1; j < i; j++)
            {
                temp.Add(result[j] + result[j - 1]);
            }

            temp.Add(1);

            result = temp.ToArray();
        }

        return result;
    }

    public int MinDepth(TreeNode root)
    {
        if (root == null) return 0;

        if (root.left == null)
        {
            return MinDepth(root.right) + 1;
        }

        if (root.right == null)
        {
            return MinDepth(root.left) + 1;
        }

        return Math.Min(MinDepth(root.left), MinDepth(root.right)) + 1;
    }

    public int RomanToInt(string s)
    {
        var dict = new Dictionary<char, int>()
        {
            { 'I', 1 },
            { 'V', 5 },
            { 'X', 10 },
            { 'L', 50 },
            { 'C', 100 },
            { 'D', 500 },
            { 'M', 1000 }
        };

        var result = 0;
        var step = 0;

        while (step < s.Length)
        {
            if (step == s.Length - 1)
            {
                result += dict[s[step]];
            }
            else if ((s[step + 1] == 'V' || s[step + 1] == 'X') && s[step] == 'I')
            {
                result += dict[s[step + 1]] - dict[s[step]];
                step++;
            }
            else if ((s[step + 1] == 'L' || s[step + 1] == 'C') && s[step] == 'X')
            {
                result += dict[s[step + 1]] - dict[s[step]];
                step++;
            }
            else if ((s[step + 1] == 'D' || s[step + 1] == 'M') && s[step] == 'C')
            {
                result += dict[s[step + 1]] - dict[s[step]];
                step++;
            }
            else
            {
                result += dict[s[step]];
            }

            step++;
        }

        return result;
    }

    public int[] SmallerNumbersThanCurrent(int[] nums)
    {
        var result = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = 0; j < nums.Length; j++)
            {
                if (nums[i] > nums[j])
                {
                    result[i]++;
                }
            }
        }

        return result;
    }

    public bool IsSameTree(TreeNode p, TreeNode q)
    {
        if (p == null && q == null) return true;
        if (p?.val != q?.val) return false;
        return IsSameTree(p.left, q.left) && IsSameTree(p.right, q.right);
    }

    public bool ValidPalindrome(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        return ValidPalindrome(s, left, right, true);
    }

    private bool ValidPalindrome(string s, int left, int right, bool canSkip)
    {
        while (left < right)
        {
            if (s[left] != s[right])
            {
                if (!canSkip)
                {
                    return false;
                }

                return ValidPalindrome(s, left + 1, right, false) ||
                        ValidPalindrome(s, left, right - 1, false);
            }

            left++;
            right--;
        }

        return true;
    }

    public IList<int> FindDisappearedNumbers(int[] nums)
    {
        var result = new List<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            nums[Math.Abs(nums[i]) - 1] = -Math.Abs(nums[Math.Abs(nums[i]) - 1]);
        }

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] > 0)
            {
                result.Add(i + 1);
            }
        }

        return result;
    }

    public int MissingNumber(int[] nums)
    {
        var expected = 0;
        var current = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            current ^= nums[i];
            expected ^= i + 1;
        }

        return expected ^ current;
    }

    public int SingleNumber(int[] nums)
    {
        var result = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            result = result ^ nums[i];
        }

        return result;
    }

    public IList<IList<int>> Permute(int[] nums)
    {
        List<IList<int>> result = new List<IList<int>>();
        BackTrack(new List<int>(), nums, result);
        return result;
    }

    private void BackTrack(List<int> current, int[] nums, List<IList<int>> result)
    {
        if (current.Count == nums.Length)
        {
            result.Add(new List<int>(current));
            return;
        }

        for (int i = 0; i < nums.Length; i++)
        {
            if (current.Contains(nums[i]))
            {
                continue;
            }

            current.Add(nums[i]);

            BackTrack(current, nums, result);

            current.RemoveAt(current.Count - 1);
        }
    }

    /*    public int Search(int[] nums, int target)
        {
            if (nums.Length == 1)
            {
                return nums[0] == target ? 0 : -1;
            }

            var left = 0;
            var right = nums.Length - 1;

            while (right >= left)
            {
                var pivot = left + (right - left) / 2;

                if (nums[pivot] == target)
                {
                    return pivot;
                }

                if (nums[right] == target)
                {
                    return right;
                }

                if (nums[left] == target)
                {
                    return left;
                }

                if (nums[left] < nums[pivot])
                {
                    if (nums[left] <= target && target < nums[pivot])
                    {
                        right = pivot - 1;
                    }
                    else
                    {
                        left = pivot + 1;
                    }
                }
                else
                {
                    if (nums[pivot] < target && target <= nums[right])
                    {
                        left = pivot + 1;
                    }
                    else
                    {
                        right = pivot - 1;
                    }
                }
            }

            return -1;
        }
    */

    public int RemoveDuplicates(int[] nums)
    {
        if (nums.Length <= 1)
        {
            return nums.Length;
        }

        var left = 0;
        var right = 1;
        var length = 1;

        while (right < nums.Length)
        {
            if (nums[left] != nums[right])
            {
                left++;
                length++;
                nums[left] = nums[right];
            }

            right++;
        }

        return length;
    }

    public int LengthOfLIS(int[] nums)
    {
        if (nums.Length < 2)
        {
            return nums.Length;
        }

        var dp = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++)
        {
            dp[i] = 1;

            for (var j = 0; j < i; j++)
            {
                if (nums[j] < nums[i])
                {
                    dp[i] = Math.Max(dp[i], dp[j] + 1);
                }
            }
        }

        return dp.Max();
    }

    int Rob(int[] nums, int i)
    {
        if (i < 0) return 0;
        if (i == 0) return nums[0];

        int robCurrent = nums[i] + Rob(nums, i - 2);
        int skipCurrent = Rob(nums, i - 1);

        return Math.Max(robCurrent, skipCurrent);
    }

    public int CoinChange(int[] coins, int amount)
    {
        var dp = new int[amount + 1];
        Array.Fill(dp, amount + 1);

        dp[0] = 0;

        for (var i = 1; i <= amount; i++)
        {
            foreach (var coin in coins)
            {
                if (coin <= i)
                {
                    dp[i] = Math.Min(dp[i], 1 + dp[i - coin]);
                }
            }
        }

        return dp[amount] > amount ? -1 : dp[amount];

    }

    public IList<IList<int>> Generate(int numRows)
    {
        var result = new List<IList<int>>();

        if (numRows >= 1)
        {
            result.Add(new List<int> { 1 });
        }

        if (numRows >= 2)
        {
            result.Add(new List<int> { 1, 1 });
        }

        for (int i = 3; i <= numRows; i++)
        {
            var row = new List<int>() { 1 };

            for (int j = 1; j < i - 1; j++)
            {
                row.Add(result.Last()[j - 1] + result.Last()[j]);
            }

            row.Add(1);

            result.Add(row);
        }

        return result;
    }

    public int ClimbStairs(int n)
    {
        if (n == 1) return 1;
        if (n == 2) return 2;

        int prev1 = 1;
        int prev2 = 2;
        int current = 0;

        for (int i = 3; i <= n; i++)
        {
            current = prev1 + prev2;
            prev1 = prev2;
            prev2 = current;
        }

        return current;
    }

    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        if (source == destination) return true;

        var graph = new List<int>[n];

        foreach (var edge in edges)
        {
            var v = edge[0];
            var u = edge[1];

            if (graph[v] == null)
            {
                graph[v] = [];
            }

            if (graph[u] == null)
            {
                graph[u] = [];
            }

            graph[v].Add(u);
            graph[u].Add(v);
        }

        var visited = new bool[n];

        return DFS(graph, source, destination, visited);
    }

    private bool DFS(List<int>[] graph, int source, int destination, bool[] visited)
    {
        visited[source] = true;
        var edge = graph[source];

        if (edge == null)
        {
            return false;
        }

        foreach (var e in edge)
        {
            if (visited[e]) continue;

            if (e == destination) return true;
            var success = DFS(graph, e, destination, visited);
            if (success) return true;
        }

        return false;
    }

    public TreeNode InsertIntoBST(TreeNode root, int val)
    {
        if (root == null)
        {
            return new TreeNode(val);
        }

        if (val < root.val)
        {
            root.left = InsertIntoBST(root.left, val);
        }
        else
        {
            root.right = InsertIntoBST(root.right, val);
        }

        return root;
    }

    public bool IsValidBST(TreeNode root)
    {
        if (root == null) return true;

        return IsValidBST(root, long.MinValue, long.MaxValue);
    }

    public bool IsValidBST(TreeNode node, long min, long max)
    {
        if (node == null) return true;

        if (node.val <= min || node.val >= max)
        {
            return false;
        }

        return IsValidBST(node.left, min, node.val) &&
            IsValidBST(node.right, node.val, max);
    }

    public IList<double> LevelOrder(TreeNode root)
    {
        if (root == null) return null;

        var result = new List<double>();
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var levelNumber = queue.Count;
            var sum = 0D;

            for (int i = 0; i < levelNumber; i++)
            {
                var node = queue.Dequeue();
                sum += node.val;

                if (node.left != null)
                {
                    queue.Enqueue(node.left);
                }

                if (node.right != null)
                {
                    queue.Enqueue(node.right);
                }
            }

            result.Add(sum / levelNumber);
        }

        return result;
    }

    public int DiameterOfBinaryTree(TreeNode root)
    {
        if (root == null) return 0;

        var maxDiameter = 0;

        GetDepth(root, ref maxDiameter);

        return maxDiameter;
    }

    public int GetDepth(TreeNode node, ref int maxDiameter)
    {
        if (node == null) return 0;
        var leftDepth = GetDepth(node.left, ref maxDiameter);
        var rightDepth = GetDepth(node.right, ref maxDiameter);

        var diameterThroughNode = leftDepth + rightDepth;
        maxDiameter = Math.Max(maxDiameter, diameterThroughNode);

        return Math.Max(leftDepth, rightDepth) + 1;
    }

    public bool HasPathSum(TreeNode root, int targetSum)
    {
        if (root == null)
        {
            return false;
        }

        if (targetSum - root.val == 0 && root.left == null && root.right == null)
        {
            return true;
        }

        return HasPathSum(root.left, targetSum - root.val) || HasPathSum(root.right, targetSum - root.val);
    }

    public bool IsSymmetric(TreeNode root)
    {
        if (root == null)
        {
            return true;
        }

        return IsMirror(root.left, root.right);
    }

    private bool IsMirror(TreeNode left, TreeNode right)
    {
        if (left == null && right == null)
        {
            return true;
        }

        if (left?.val != right?.val)
        {
            return false;
        }

        return IsMirror(left?.left, right?.right) && IsMirror(left.right, right.left);
    }

    public IList<int> InorderTraversal(TreeNode root)
    {
        var list = new List<int>();
        var result = InorderTraversal(root, list);

        return result;
    }

    private IList<int> InorderTraversal(TreeNode root, IList<int> list)
    {
        if (root == null)
        {
            return list;
        }

        InorderTraversal(root.left, list);

        list.Add(root.val);

        InorderTraversal(root.right, list);

        return list;
    }

    public TreeNode InvertTree(TreeNode root)
    {
        if (root == null)
        {
            return root;
        }

        var temp = root.left;
        root.left = InvertTree(root.right);
        root.right = InvertTree(temp);

        return root;
    }

    public int MaxDepth(TreeNode root)
    {
        if (root == null)
        {
            return 0;
        }

        var leftTreeDepth = MaxDepth(root.left);
        var rightTreeDepth = MaxDepth(root.right);

        return Math.Max(leftTreeDepth, rightTreeDepth);
    }

    public TreeNode SortedArrayToBST(int[] nums)
    {
        if (nums.Length <= 0)
        {
            return null;
        }

        var mid = nums.Length / 2;
        var leftArray = new int[mid];
        var rightArray = new int[nums.Length - mid - 1];

        Array.Copy(nums, leftArray, mid);
        Array.Copy(nums, mid + 1, rightArray, 0, nums.Length - mid - 1);

        var tree = new TreeNode(nums[mid], SortedArrayToBST(leftArray), SortedArrayToBST(rightArray));
        return tree;
    }

    public int FirstUniqChar(string s)
    {
        var dict = new Dictionary<char, int>();

        foreach (var letter in s)
        {
            if (dict.ContainsKey(letter))
            {
                dict[letter]++;
            }
            else
            {
                dict.Add(letter, 1);
            }
        }

        for (var i = 0; i < s.Length; i++)
        {
            if (dict[s[i]] == 1)
            {
                return i;
            }
        }

        return -1;
    }

    /*    public int[] TopKFrequent(int[] nums, int k)
        {
            var dictionary = new Dictionary<int, int>();

            foreach (var n in nums)
            {
                if (dictionary.ContainsKey(n))
                {
                    dictionary[n]++;
                }
                else
                {
                    dictionary.Add(n, 1);
                }
            }

            var arrays = new List<int>[nums.Length];

            foreach (var pair in dictionary)
            {
                if (arrays[pair.Value] == null)
                {
                    arrays[pair.Value] = [];
                }

                arrays[pair.Value].Add(pair.Key);
            }

            var filledArray = new List<int>();

            for (var i = arrays.Length - 1; i >= 0 && filledArray.Count < k; i--)
            {
                if (arrays[i] != null)
                {
                    filledArray.AddRange(arrays[i]);
                }
            }

            return filledArray.Take(k).ToArray();
        }*/

    public bool ContainsDuplicate(int[] nums)
    {
        return nums.Length == new HashSet<int>(nums).Count;
    }

    public void SortColors1(int[] nums)
    {
        var left = 0;
        var current = 0;
        var right = nums.Length - 1;

        while (current < right)
        {
            if (nums[current] == 2)
            {
                var temp = nums[current];
                nums[current] = nums[right];
                nums[right] = temp;

                right--;
                continue;
            }
            else if (nums[current] == 0)
            {
                var temp = nums[current];
                nums[current] = nums[left];
                nums[left] = temp;

                left--;
            }

            current++;
        }
    }

    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length)
        {
            return false;
        }

        var length = s.Length;
        var leftArray = new int[length];
        var rightArray = new int[length];

        for (var i = 0; i < length; i++)
        {
            leftArray[i] = s[i];
            rightArray[i] = t[i];
        }

        for (var i = 0; i < length; i++)
        {
            var temp1 = leftArray[i];
            var temp2 = rightArray[i];
            var j = i - 1;
            var k = i - 1;

            while (j >= 0 && leftArray[j] > temp1)
            {
                leftArray[j + 1] = leftArray[j];
                j--;
            }

            leftArray[j + 1] = temp1;

            while (k >= 0 && rightArray[k] > temp2)
            {
                rightArray[k + 1] = rightArray[k];
                k--;
            }

            rightArray[k + 1] = temp2;
        }

        for (var i = 0; i < length; i++)
        {
            if (leftArray[i] != rightArray[i])
            {
                return false;
            }
        }


        return true;
    }

    public void Merge(int[] nums1, int m, int[] nums2, int n)
    {
        var index1 = m - 1;
        var index2 = n - 1;

        for (int i = nums1.Length - 1; i >= 0; i--)
        {
            if (index1 < 0)
            {
                nums1[i] = nums2[index2];
                index2--;
                continue;
            }

            if (index2 < 0)
            {
                nums1[i] = nums1[index1];
                index1--;
                continue;
            }

            if (nums1[index1] <= nums2[index2])
            {
                nums1[i] = nums2[index2];
                index2--;
            }
            else
            {
                nums1[i] = nums1[index1];
                index1--;
            }
        }
    }

    public void InsertSort(int[] nums)
    {
        for (int i = 1; i < nums.Length; i++)
        {
            var temp = nums[i];
            var j = i - 1;

            while (j >= 0 && nums[j] > temp)
            {
                nums[j + 1] = nums[j];
                j--;
            }

            nums[j + 1] = temp;
        }
    }


    public bool IsValid(string s)
    {
        var dict = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' },
        };

        var stack = new Stack<char>();

        foreach (var letter in s)
        {
            if (dict.ContainsValue(letter))
            {
                stack.Push(letter);
            }
            else if (stack.Count == 0 || stack.Pop() != dict[letter])
            {
                return false;
            }
        }

        return stack.Count == 0;
    }

    public bool IsPalindrome(string s)
    {
        var left = 0;
        var right = s.Length - 1;

        while (left < right)
        {
            if (!char.IsLetterOrDigit(s[left]))
            {
                left++;
                continue;
            }

            if (!char.IsLetterOrDigit(s[right]))
            {
                right--;
                continue;
            }

            if (char.ToLower(s[left]) != char.ToLower(s[right]))
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    public ListNode DeleteDuplicates(ListNode head)
    {
        if (head?.next == null)
        {
            return head;
        }

        var currentNode = head;

        while (currentNode != null)
        {
            if (currentNode.next == null)
            {
                break;
            }

            if (currentNode.val == currentNode.next.val)
            {
                currentNode.next = currentNode.next?.next;
                continue;
            }

            currentNode = currentNode.next;
        }

        return head;
    }

    public int CalPoints(string[] operations)
    {
        var sum = 0;
        var stack = new Stack<int>();
        var supportStack = new Stack<int>();

        foreach (var operation in operations)
        {
            if (int.TryParse(operation, out var point))
            {
                if (stack.Count > 0)
                {
                    supportStack.Push(stack.Peek());
                }

                stack.Push(point);
                sum += stack.Peek();
                continue;
            }

            if (stack.Count == 0)
            {
                continue;
            }

            if (operation == "C")
            {
                sum -= stack.Pop();
                if (supportStack.Count > 0)
                {
                    supportStack.Pop();
                }
            }

            if (operation == "D")
            {
                supportStack.Push(stack.Peek());
                stack.Push(stack.Peek() * 2);
                sum += stack.Peek();
            }

            if (operation == "+")
            {
                var temp = stack.Peek();

                stack.Push(stack.Peek() + supportStack.Peek());
                supportStack.Push(temp);

                sum += stack.Peek();
            }
        }

        return sum;
    }

    /*    public int[] TwoSum(int[] numbers, int target)
        {
            if (numbers.Length < 2)
            {
                return new int[0];
            }

            var left = 0;
            var right = numbers.Length - 1;

            while (left < right)
            {
                var sum = numbers[left] + numbers[right];
                if (sum == target)
                {
                    return new int[] { left + 1, right + 1 };
                }

                if (sum > target)
                {
                    right--;
                }
                else
                {
                    left++;
                }
            }

            return new int[0];
        }*/


    //Input: nums = [2,5,1,3,4,7], n = 3
    //Output: [2, 3, 5, 4, 1, 7]
    //Explanation: Since x1 = 2, x2 = 5, x3 = 1, y1 = 3, y2 = 4, y3 = 7 then the answer is [2, 3, 5, 4, 1, 7].
    public int[] Shuffle(int[] nums, int n)
    {
        var shuffleArray = new int[nums.Length];

        for (int i = 0; i < nums.Length / 2; i++)
        {
            shuffleArray[i * 2] = nums[i];
            shuffleArray[i * 2 + 1] = nums[i + n];
        }

        return shuffleArray;
    }

    public int[] FindErrorNums(int[] nums)
    {
        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] == nums[i + 1])
            {
                return new int[] { nums[i], nums[i] + 1 };
            }
        }

        return new int[0];
    }

    public int SearchInsert(int[] nums, int target)
    {
        if (nums.Length == 0)
        {
            return -1;
        }

        if (target > nums[nums.Length - 1])
        {
            return nums.Length;
        }

        if (target < nums[0])
        {
            return 0;
        }

        var result = 0;
        var left = 0;
        var right = nums.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] == target)
            {
                result = mid;
                break;
            }


            if (nums[mid] > target)
            {
                right = mid - 1;
            }
            else
            {
                left = mid + 1;
                result = mid + 1;
            }
        }

        return result;
    }

    public int Fib(int n)
    {
        if (n == 0 || n == 1)
        {
            return n;
        }

        return Fib(n - 1) + Fib(n - 2);
    }

    public void DrawMatrix(int[][] matrix)
    {
        for (var i = 0; i < matrix.Length; i++)
        {
            for (var j = 0; j < matrix[i].Length; j++)
            {
                Console.Write(matrix[i][j] + " ");
            }
            Console.WriteLine();
        }
    }

    public bool HasCycle(ListNode head)
    {
        if (head.next == null)
        {
            return false;
        }

        var slow = head;
        var fast = head.next;

        while (fast != null)
        {
            if (slow == fast)
            {
                return true;
            }

            if (fast.next?.next == null)
            {
                return false;
            }

            slow = slow.next;
            fast = fast.next.next;
        }

        return false;
    }
}
