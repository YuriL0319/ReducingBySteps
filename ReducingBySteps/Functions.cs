using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ReducingBySteps
{
    public class ExtClass
    {

        private static bool FindSquares(long remainingSum, long maxSquareRoot, List<long> result)
        {
            //Console.WriteLine($"START sum = {remainingSum} maxSquareRoot = {maxSquareRoot} | {string.Join(", ", result)}");
            if (remainingSum == 0)
            {
                Console.WriteLine($"END1 | {string.Join(", ", result)}");
                // Успех: нашли разложение
                return true;
            }
            for (long i = Math.Min(maxSquareRoot, (long)Math.Sqrt(remainingSum)); i > 0; i--)
            {
                long square = i * i;
                if (remainingSum >= square)
                {
                    // Добавляем текущее число в результат
                    result.Add(i);
                    if (FindSquares(remainingSum - square, i - 1, result))
                    {
                        //Console.WriteLine($"END2 | {string.Join(", ", result)}");
                        // Если нашли решение, возвращаем true
                        return true;
                    }
                    // Убираем число, если не нашли решение
                    result.RemoveAt(result.Count - 1);
                }
            }
            // Не удалось найти разложение
            return false;
        }
        public static void CountAll3(int[][] sets, int index, int[] currentList, HashSet<int[]> resultList)
        {
            if (index == sets.Length)
            {
                //resultList.Add(currentList.ToArray());
                resultList.Add((int[])currentList.Clone());
                Console.Write($"END currentList count: {currentList.Length} countAll({resultList.Count})  | ");
                Console.WriteLine($"{string.Join(",", currentList.ToArray())}");
                return;
            }
            foreach (var item in sets[index])
            {
                currentList[index] = item;
                CountAll3(sets, index + 1, currentList, resultList);
            }
        }

        //последовательность в последовательности
        public static void CountAll1(int max, char[] a, char[] b, int index1, int index2, List<char> currentList, HashSet<string> resultList)
        {
            //Console.WriteLine($"START index1 = {index1} index2 = {index2} count = {currentList.Count}");
            for (var i = index1; i < a.Length; i++)
            {
                for (var j = index2; j < b.Length; j++)
                {
                    if (a[i] == b[j])
                    {
                        currentList.Add(a[i]);
                        if (max < currentList.Count)
                        {
                            max = Math.Max(max, currentList.Count);
                            string str = string.Join("", currentList.ToArray());
                            if (resultList.Add(str))
                            {
                                //Console.WriteLine($"{str}");
                            }
                        }

                        //Console.WriteLine($"ADD1 index1 = {i} | {string.Join(",", currentList.ToArray())} count = {currentList.Count}");
                        // Рекурсивный вызов с обновленными индексами
                        CountAll1(max, a, b, i + 1, j + 1, currentList, resultList);
                        // Удаляем последний добавленный элемент для отката
                        currentList.RemoveAt(currentList.Count - 1);
                    }
                }
            }
        }
        //монеты
        public static void CountAll(int sum, int[] coins, int index, List<int> currentList, List<List<int>> resultList)
        {
            Console.WriteLine($"START index = {index} sum = {sum}");
            if (sum == 0)
            {
                //var list = new List<int>();
                //list.AddRange(currentList);
                //resultList.Add(list);
                resultList.Add(new List<int>(currentList));
                Console.Write($"END currentList count: {currentList.Count} countAll({resultList.Count})  sum = {sum} | ");
                Console.WriteLine($"{string.Join(",", currentList.ToArray())}");
                return;
            }
            if (sum < 0)
            {
                return;
            }
            //for (index = 0; index < coins.Length; index++)
            for (int i = index; i < coins.Length; i++)
            {
                // Добавляем монету в текущую комбинацию
                currentList.Add(coins[i]);
                Console.WriteLine($"index = {i} | {string.Join(",", currentList.ToArray())}  sum = {sum}");
                // Рекурсивно ищем оставшуюся сумму с тем же индексом (чтобы использовать ту же монету снова)
                CountAll(sum - coins[i], coins, i, currentList, resultList);
                // Убираем последнюю добавленную монету для поиска других комбинаций
                currentList.RemoveAt(currentList.Count - 1);
            }
        }
        public static List<long> GetDivisors(long n)
        {
            List<long> divisors = new List<long>();

            // Проверяем делители от 1 до √N
            for (long i = 1; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) // Если i — делитель
                {
                    divisors.Add(i); // Добавляем i
                    if (i != n / i) // Добавляем также N/i, если это не то же самое
                    {
                        divisors.Add(n / i);
                    }
                }
            }

            divisors.Sort(); // Сортируем делители для удобства
            return divisors;
        }
        /*
        public static bool IsPrime(ulong n)
        {
            if (n < 2)
                return false;

            //ulong[] bases = { 2, 325, 9375, 28178, 450775, 9780504, 1795265022 };
            //ulong[] bases = { 2, 3, 5, 7 }; // Уменьшено количество баз для теста
            ulong[] bases = { 2, 3 }; // Уменьшено количество баз для теста

            if (n == 2)
                return true;
            if ((n & 1) == 0)
                return false;

            ulong d = n - 1;
            int s = 0;
            while ((d & 1) == 0)
            {
                d >>= 1;
                s++;
            }

            foreach (ulong a in bases)
            {
                if (a % n == 0) return true; // a == n

                ulong x = ModPow(a, d, n);
                if (x == 1 || x == n - 1)
                    continue;

                bool composite = true;
                for (int r = 1; r < s; r++)
                {
                    x = ModMul(x, x, n);
                    if (x == n - 1)
                    {
                        composite = false;
                        break;
                    }
                }
                if (composite) return false;
            }
            return true;
        }

        // Быстрое умножение по модулю для ulong (чтоб избежать переполнения)
        private static ulong ModMul(ulong a, ulong b, ulong mod)
        {
            ulong result = 0;
            a %= mod;
            while (b > 0)
            {
                if ((b & 1) != 0)
                {
                    result = (result + a) % mod;
                }
                a = (a << 1) % mod;
                b >>= 1;
            }
            return result;
        }

        // Быстрое возведение в степень по модулю
        private static ulong ModPow(ulong baseVal, ulong exponent, ulong modulus)
        {
            ulong result = 1UL;
            ulong power = baseVal % modulus;
            while (exponent > 0)
            {
                if ((exponent & 1) != 0)
                    result = ModMul(result, power, modulus);
                power = ModMul(power, power, modulus);
                exponent >>= 1;
            }
            return result;
        }
        */
        public static int PrimeCount(long n)
        {
            int count = 0;
            for (long d = 2; d * d <= n; d++)
            {
                while (n % d == 0)
                {
                    count++;
                    n /= d;
                }
            }
            if (n > 1) count++;
            return count;
        }
        /*
        public static long CountPrime(long number, int k)
        {
            if (number <= 1) return 0;
            if (number == 2) return 1;

            int count = 0;

            // Проверка делимости на 2
            while (number % 2 == 0)
            {
                count++;
                number /= 2;
            }

            if (count > k) return -1; // Проверка на количество

            // Проверка делимости на нечётные числа
            for (long i = 3; i * i <= number; i += 2)
            {
                while (number % i == 0)
                {
                    count++;
                    number /= i;
                }

                if (count > k) return -1; // Проверка на количество
            }

            // Если осталась часть больше 2, это простой множитель
            if (number > 2)
            {
                count++;
            }

            return count;
        }
        */
        private static HashSet<ulong> primeCache = new HashSet<ulong>();
        private static HashSet<ulong> noPrimeCache = new HashSet<ulong>();
        public static bool IsPrimeCached(ulong n)
        {
            if (primeCache.Contains(n)) return true;
            if (noPrimeCache.Contains(n)) return false;
            bool prime = IsPrime(n);

            if (prime)
            {
                primeCache.Add(n);
                return true;
            }
            else
            {
                noPrimeCache.Add(n);
                return false;
            }


        }
        public static ulong ReverseNumber(ulong number)
        {
            ulong reversed = 0;
            while (number > 0)
            {
                reversed = reversed * 10 + number % 10;
                number /= 10;
            }
            return reversed;
        }
        /*
        public static ulong ReverseNumber(ulong number)
        {
            // Определяем максимальное количество цифр в числе
            int digitCount = (int)Math.Floor(Math.Log10(number) + 1);
            ulong reversed = 0;

            for (int i = 0; i < digitCount; i++)
            {
                reversed = reversed * 10 + number % 10;
                number /= 10;
            }

            return reversed;
        }
        */
        static void Swap(ref char a, ref char b)
        {
            char temp = a;
            a = b;
            b = temp;
        }
        static void GeneratePermutations(char[] arr, int index, HashSet<string> result)
        {
            if (index == arr.Length - 1)
            {
                string str = new string(arr);
                if (str == str.TrimStart('0'))
                {
                    result.Add(str); // Добавляем текущую перестановку в результат
                }

                return;
            }

            for (int i = index; i < arr.Length; i++)
            {
                Swap(ref arr[index], ref arr[i]); // Меняем местами текущий элемент с элементом на позиции i
                GeneratePermutations(arr, index + 1, result); // Рекурсивно генерируем перестановки для следующего индекса
                Swap(ref arr[index], ref arr[i]); // Возвращаем элементы обратно
            }
        }
        public static int SumDigit(int n)
        {
            int result = 0;
            char[] chars = n.ToString().ToCharArray();
            foreach (char c in chars)
            {
                result += Convert.ToInt32(c - '0');
            }
            return result;
        }
        public static int GetResultMOD(int a, int b, int mod)
        {
            return (a - (b % mod) + mod) % mod;
        }

        //проверка на простое число

        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i <= Math.Sqrt(number); i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        public static bool IsPrime(ulong number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (ulong i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0) return false;
            }

            return true;
        }
        //поиск следующего простого числа
        public static int GetNextPrime(int n)
        {
            n++; // Переходим к следующему числу
            while (!IsPrime(n))
            {
                n++;
            }
            return n;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="n"></param>        до какого числа искать простые числа
        /// <param name="current"></param>  
        /// <param name="start"></param>    от какого
        /// <param name="results"></param>
        // FindFactorizations(targetDivisors, new List<int>(), 2, factorizations);
        // получаем списко всех возможных делителей числа n
        // например, для числа 100
        //2, 2, 5, 5,
        //2, 2, 25,
        //2, 5, 10,
        //2, 50,
        //4, 5, 5,
        //4, 25,
        //5, 20,
        //10, 10,
        //100,
        public static void FindFactorizations(int n, List<int> current, int start, List<int[]> results)
        {
            if (n == 1)
            {
                results.Add(current.ToArray());
                return;
            }

            for (int i = start; i <= n; i++)
            {
                if (n % i == 0)
                {
                    current.Add(i);
                    FindFactorizations(n / i, current, i, results);
                    current.RemoveAt(current.Count - 1);
                }
            }
        }

        public static BigInteger GetNOK(BigInteger x, BigInteger y)
        {
            BigInteger res = x * y / GetNOD(x, y);
            return res;
        }
        public static BigInteger GetNOD(BigInteger val1, BigInteger val2)
        {
            if (val2 == 0)
            {
                return val1;
            }
            else
            {
                return GetNOD(val2, val1 % val2);
            }

        }

        public static string ThueMorse(int n)
        {
            string result = "0";
            int value = 0;
            char[] chars = new char[n];
            chars[0] = '0';
            for (int i = 1; i < n; i++)
            {

                int bits = i ^ (i - 1);
                int bitLen = (int)(Math.Log2(bits)) + 1;
                int res = (bitLen + 1) & 1;
                if (res == 0)
                {
                    value = 1 - value;
                }
                chars[i] = value == 0 ? '0' : '1';
            }
            result = new string(chars);
            Console.WriteLine($"result = {result}");
            return result;
        }
        public static void Swap(ref char[] arr, int a, int b)
        {
            char temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
        }
        public static long NextBiggerNumber(long n)
        {
            long result = -1;
            char[] chars = n.ToString().ToCharArray();
            bool find = false;
            Array.Reverse(chars);
            for (int i = 0; i < chars.Length - 1; i++)
            {
                Console.WriteLine($"chars[i] = {chars[i]}");
                if (chars[i] > chars[i + 1])
                {
                    int index1 = i + 1;
                    int value1 = chars[i + 1];
                    Console.WriteLine($"index1 = {index1} value1 = {value1}");
                    int index = -1;
                    int diff = 10;
                    for (int j = 0; j < index1; j++)
                    {
                        int diff1 = Math.Abs(value1 - chars[j]);
                        Console.WriteLine($"diff1 = {diff1} value1 = {value1} chars[j] = {chars[j]}");
                        if (diff1 < diff && value1 < chars[j])
                        {
                            diff = diff1;
                            index = j;
                        }
                        if (diff1 == 0)
                        {
                            index = -1;
                            diff = 10;
                        }

                    }
                    Console.WriteLine($"index = {index}");
                    if (index != -1)
                    {
                        Swap(ref chars, index1, index);
                        Array.Reverse(chars, 0, index1);
                        find = true;
                        break;
                    }

                }
            }

            if (find)
            {
                Array.Reverse(chars);
                string str = new string(chars);
                result = Convert.ToInt64(str);
            }

            Console.WriteLine($"result = {result}");
            return result;
        }



    }
}
