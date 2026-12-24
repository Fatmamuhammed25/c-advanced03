using System;
using System.Collections.Generic;

namespace Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            StudentGradeManager();
            Leaderboard();
            PhoneBook();
            UniqueEmailValidator();
            PrintQueueSimulator();
            BrowserHistory();
        }

        #region Exercise 1: Student Grade Manager
        static void StudentGradeManager()
        {
            Console.WriteLine("===== Exercise 1: Student Grade Manager =====");

            // List<int>: dynamic size, keeps order, has Sort / Find / FindAll / RemoveAll

            // 1. Create the collection
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // 2. Print the collection, Count, first and last grade
            Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First: {grades[0]}");
            Console.WriteLine($"Last: {grades[grades.Count - 1]}");

            // 3. Sort ascending
            grades.Sort();
            Console.WriteLine($"Sorted: {string.Join(", ", grades)}");

            // 4. First grade above 90 (in the sorted list)
            int firstAbove90 = grades.Find(g => g > 90);
            Console.WriteLine($"First grade above 90: {firstAbove90}");

            // 5. All failing grades
            List<int> failing = grades.FindAll(g => g < 75);
            Console.WriteLine($"Failing grades: {string.Join(", ", failing)}");

            // 6. Remove failing grades
            int removed = grades.RemoveAll(g => g < 75);
            Console.WriteLine($"Removed {removed} grades");
            Console.WriteLine($"After removing: {string.Join(", ", grades)}");

            // 7. Is there any grade equal to 100?
            bool has100 = grades.Exists(g => g == 100);
            Console.WriteLine($"Any grade equals 100? {has100}");

            // 8. Convert each grade to "Grade: X"
            List<string> gradeStrings = grades.ConvertAll(g => $"Grade: {g}");
            Console.WriteLine(string.Join(" | ", gradeStrings));
            Console.WriteLine();
        }
        #endregion

        #region Exercise 2: Leaderboard
        static void Leaderboard()
        {
            Console.WriteLine("===== Exercise 2: Leaderboard =====");

            // SortedList<TKey, TValue> sorts by key (score) automatically
            // and allows access by index. Note: keys (scores) must be unique.

            // 1. Add players
            SortedList<int, string> leaderboard = new SortedList<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            // 2. Print all entries (sorted ascending by score)
            PrintLeaderboard(leaderboard);

            // 3. First key and first value
            Console.WriteLine($"First key: {leaderboard.Keys[0]}");
            Console.WriteLine($"First value: {leaderboard.Values[0]}");

            // 4. Check if score 500 exists
            Console.WriteLine($"Score 500 exists? {leaderboard.ContainsKey(500)}");

            // 5. Safely get the player with score 999
            if (leaderboard.TryGetValue(999, out string? player))
                Console.WriteLine($"Player with 999: {player}");
            else
                Console.WriteLine("No player with score 999");

            // 6. Remove score 200 and print the updated list
            leaderboard.Remove(200);
            Console.WriteLine("After removing score 200:");
            PrintLeaderboard(leaderboard);
            Console.WriteLine();
        }

        static void PrintLeaderboard(SortedList<int, string> leaderboard)
        {
            foreach (KeyValuePair<int, string> entry in leaderboard)
                Console.WriteLine($"{entry.Key} : {entry.Value}");
        }
        #endregion

        #region Exercise 3: Phone Book
        static void PhoneBook()
        {
            Console.WriteLine("===== Exercise 3: Phone Book =====");

            // Dictionary<name, phone>: fast lookup by a unique key

            // 1. Create with 4 contacts
            Dictionary<string, string> phoneBook = new Dictionary<string, string>
            {
                { "Ahmed", "01012345678" },
                { "Sara", "01123456789" },
                { "Ali", "01234567890" },
                { "Mona", "01512345678" }
            };

            // 2. Add or update using []
            phoneBook["Omar"] = "01098765432";
            Console.WriteLine($"Omar: {phoneBook["Omar"]}");

            // 3. Duplicate using Add() throws ArgumentException
            try
            {
                phoneBook.Add("Ahmed", "01000000000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            // 4. Duplicate using TryAdd() returns false without an exception
            bool added = phoneBook.TryAdd("Sara", "01100000000");
            Console.WriteLine($"TryAdd succeeded? {added}");

            // 5. Search for a contact that doesn't exist
            if (phoneBook.TryGetValue("Khaled", out string? phone))
                Console.WriteLine($"Khaled: {phone}");
            else
                Console.WriteLine("Khaled does not exist");

            // 6. Get a contact with a fallback value
            string result = phoneBook.GetValueOrDefault("Youssef", "Not Found");
            Console.WriteLine($"Youssef: {result}");

            // 7. All keys on one line, all values on another
            Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
            Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");
            Console.WriteLine();
        }
        #endregion

        #region Exercise 4: Unique Email Validator
        static void UniqueEmailValidator()
        {
            Console.WriteLine("===== Exercise 4: Unique Email Validator =====");

            // 1. HashSet with a case-insensitive comparer
            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 2. Add the emails
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // 3. Only 2 are stored: HashSet rejects duplicates, and OrdinalIgnoreCase
            // treats strings that differ only in letter case as equal.
            Console.WriteLine($"Count: {emails.Count}");
            Console.WriteLine($"Stored: {string.Join(", ", emails)}");

            // 4. Two sets
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // 5. These methods modify the set, so we work on copies of A
            HashSet<int> union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine($"UnionWith: {string.Join(", ", union)}");

            HashSet<int> intersect = new HashSet<int>(setA);
            intersect.IntersectWith(setB);
            Console.WriteLine($"IntersectWith: {string.Join(", ", intersect)}");

            HashSet<int> except = new HashSet<int>(setA);
            except.ExceptWith(setB);
            Console.WriteLine($"ExceptWith: {string.Join(", ", except)}");

            // 6. Is {1,2} a subset of A?
            HashSet<int> small = new HashSet<int> { 1, 2 };
            Console.WriteLine($"Is {{1,2}} a subset of A? {small.IsSubsetOf(setA)}");
            Console.WriteLine();
        }
        #endregion

        #region Exercise 5: Print Queue Simulator
        static void PrintQueueSimulator()
        {
            Console.WriteLine("===== Exercise 5: Print Queue Simulator =====");

            // Queue: FIFO (First In, First Out)
            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            // 1. Contents and Count
            Console.WriteLine($"Queue: {string.Join(", ", printQueue)}");
            Console.WriteLine($"Count: {printQueue.Count}");

            // 2. Peek without removing
            Console.WriteLine($"Next to print: {printQueue.Peek()}");

            // 3. Process the queue
            while (printQueue.Count > 0)
                Console.WriteLine($"Printing: {printQueue.Dequeue()}");

            // 4. TryDequeue on an empty queue: returns false, the out value is null,
            // and no exception is thrown (Dequeue would throw InvalidOperationException).
            bool success = printQueue.TryDequeue(out string? document);
            Console.WriteLine($"TryDequeue succeeded? {success}");
            Console.WriteLine($"Document is null? {document == null}");
            Console.WriteLine();
        }
        #endregion

        #region Exercise 6: Browser History
        static void BrowserHistory()
        {
            Console.WriteLine("===== Exercise 6: Browser History =====");

            // Stack: LIFO (Last In, First Out)
            Stack<string> history = new Stack<string>();

            // 1. Push 5 URLs
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            // 2. Current page
            Console.WriteLine($"Current page: {history.Peek()}");

            // 3. Back 3 times
            for (int i = 0; i < 3; i++)
                Console.WriteLine($"Leaving: {history.Pop()}");

            // 4. Current page after going back
            Console.WriteLine($"Current page: {history.Peek()}");

            // 5. TryPop on an empty stack: returns false, the out value is null,
            // and no exception is thrown (Pop would throw InvalidOperationException).
            history.Clear();
            bool success = history.TryPop(out string? page);
            Console.WriteLine($"TryPop succeeded? {success}");
            Console.WriteLine($"Page is null? {page == null}");
        }
        #endregion
    }
}