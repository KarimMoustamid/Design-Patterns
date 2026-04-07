// ============================================================================
// SINGLETON PATTERN DEMONSTRATIONS
// ============================================================================
//
// This file shows practical usage of each Singleton variant and highlights
// key characteristics: instance identity, creation timing, and thread-safety.
//
// ============================================================================

using System;
using System.Threading;
using System.Diagnostics;

namespace SingletonPatterns
{
    class Demonstrations
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SINGLETON PATTERN DEMONSTRATIONS ===\n");

            // Demonstrate each Singleton variant
            DemonstrateBasicSingleton();
            Console.WriteLine("\n" + new string('-', 60) + "\n");

            //DemonstrateThreadSafeSingleton();
            //Console.WriteLine("\n" + new string('-', 60) + "\n");

            //DemonstrateLazySingleton();
            //Console.WriteLine("\n" + new string('-', 60) + "\n");

            //DemonstrateEagerSingleton();
            //Console.WriteLine("\n" + new string('-', 60) + "\n");

            //CompareInitializationTiming();
        }

        // ======================================================================
        // DEMONSTRATION 1: BASIC SINGLETON
        // ======================================================================
        static void DemonstrateBasicSingleton()
        {
            Console.WriteLine("1. BASIC SINGLETON DEMONSTRATION");
            Console.WriteLine("   Thread-safety: NO (unsafe for concurrent access)");
            Console.WriteLine();

            // First access creates the instance
            var instance1 = BasicSingleton.Instance;
            instance1.PrintMessage();

            // Second access returns the same instance
            var instance2 = BasicSingleton.Instance;
            instance2.PrintMessage();

            // Verify they are the same object
            var areEqual = ReferenceEquals(instance1, instance2);
            Console.WriteLine($"   Same instance? {areEqual} ✓");
        }

        // ======================================================================
        // DEMONSTRATION 2: THREAD-SAFE SINGLETON
        // ======================================================================
        static void DemonstrateThreadSafeSingleton()
        {
            Console.WriteLine("2. THREAD-SAFE SINGLETON DEMONSTRATION");
            Console.WriteLine("   Thread-safety: YES (double-checked locking)");
            Console.WriteLine();

            // First access creates the instance
            var instance1 = ThreadSafeSingleton.Instance;
            instance1.PrintMessage();

            // Second access returns the same instance
            var instance2 = ThreadSafeSingleton.Instance;
            instance2.PrintMessage();

            // Verify they are the same object
            var areEqual = ReferenceEquals(instance1, instance2);
            Console.WriteLine($"   Same instance? {areEqual} ✓");

            // Demonstrate thread-safety with concurrent access
            Console.WriteLine();
            Console.WriteLine("   Testing concurrent access from 5 threads:");
            var results = new ThreadSafeSingleton[5];
            var threads = new Thread[5];

            for (int i = 0; i < 5; i++)
            {
                var index = i;
                threads[i] = new Thread(() =>
                {
                    results[index] = ThreadSafeSingleton.Instance;
                    Console.WriteLine($"   Thread {index}: Got instance {results[index].GetHashCode()}");
                });
            }

            foreach (var thread in threads)
                thread.Start();

            foreach (var thread in threads)
                thread.Join();

            // Verify all threads got the same instance
            bool allSame = true;
            for (int i = 1; i < 5; i++)
            {
                if (!ReferenceEquals(results[0], results[i]))
                {
                    allSame = false;
                    break;
                }
            }

            Console.WriteLine($"   All threads got same instance? {allSame} ✓");
        }

        // ======================================================================
        // DEMONSTRATION 3: LAZY SINGLETON
        // ======================================================================
        static void DemonstrateLazySingleton()
        {
            Console.WriteLine("3. LAZY<T> SINGLETON DEMONSTRATION");
            Console.WriteLine("   Thread-safety: YES (Lazy<T> handles it)");
            Console.WriteLine("   Initialization: Lazy (on first access)");
            Console.WriteLine();

            // First access creates the instance
            var instance1 = LazySingleton.Instance;
            instance1.PrintMessage();

            // Second access returns the same instance
            var instance2 = LazySingleton.Instance;
            instance2.PrintMessage();

            // Verify they are the same object
            var areEqual = ReferenceEquals(instance1, instance2);
            Console.WriteLine($"   Same instance? {areEqual} ✓");

            // Demonstrate thread-safety with concurrent access
            Console.WriteLine();
            Console.WriteLine("   Testing concurrent access from 5 threads:");
            var results = new LazySingleton[5];
            var threads = new Thread[5];

            for (int i = 0; i < 5; i++)
            {
                var index = i;
                threads[i] = new Thread(() =>
                {
                    results[index] = LazySingleton.Instance;
                    Console.WriteLine($"   Thread {index}: Got instance {results[index].GetHashCode()}");
                });
            }

            foreach (var thread in threads)
                thread.Start();

            foreach (var thread in threads)
                thread.Join();

            // Verify all threads got the same instance
            bool allSame = true;
            for (int i = 1; i < 5; i++)
            {
                if (!ReferenceEquals(results[0], results[i]))
                {
                    allSame = false;
                    break;
                }
            }

            Console.WriteLine($"   All threads got same instance? {allSame} ✓");
        }

        // ======================================================================
        // DEMONSTRATION 4: EAGER SINGLETON
        // ======================================================================
        static void DemonstrateEagerSingleton()
        {
            Console.WriteLine("4. EAGER SINGLETON DEMONSTRATION");
            Console.WriteLine("   Thread-safety: YES (CLR static constructor guarantee)");
            Console.WriteLine("   Initialization: Eager (at class load time)");
            Console.WriteLine();

            // Access the instance (it already exists)
            var instance1 = EagerSingleton.Instance;
            instance1.PrintMessage();

            // Second access returns the same instance
            var instance2 = EagerSingleton.Instance;
            instance2.PrintMessage();

            // Verify they are the same object
            var areEqual = ReferenceEquals(instance1, instance2);
            Console.WriteLine($"   Same instance? {areEqual} ✓");
        }

        // ======================================================================
        // DEMONSTRATION 5: INITIALIZATION TIMING COMPARISON
        // ======================================================================
        static void CompareInitializationTiming()
        {
            Console.WriteLine("5. INITIALIZATION TIMING COMPARISON");
            Console.WriteLine();

            // Note: We can't truly demonstrate timing in this way because
            // the instances are already created from the previous demonstrations.
            // But this shows the conceptual difference:
            //
            // EAGER (EagerSingleton):
            //   - Instance created when class is first referenced
            //   - In this program, it was created when we called Instance in Demo 4
            //   - Always exists in memory, even if unused
            //
            // LAZY (LazySingleton or ThreadSafeSingleton with property):
            //   - Instance created when Instance property is first accessed
            //   - More resource-efficient for rarely-used Singletons
            //   - Better for performance-sensitive applications

            Console.WriteLine("   EAGER approach (EagerSingleton):");
            Console.WriteLine("   - Instance created at class load time");
            Console.WriteLine("   - Always resident in memory");
            Console.WriteLine("   - Best when: Almost certainly needed");
            Console.WriteLine();

            Console.WriteLine("   LAZY approach (LazySingleton, ThreadSafeSingleton):");
            Console.WriteLine("   - Instance created on first access only");
            Console.WriteLine("   - Only uses memory if actually used");
            Console.WriteLine("   - Best when: Might not be needed in all scenarios");
            Console.WriteLine();

            Console.WriteLine("   RECOMMENDATION:");
            Console.WriteLine("   - Use Lazy<T> for most scenarios (modern, clean, efficient)");
            Console.WriteLine("   - Use Eager only when you know it's needed immediately");
        }
    }
}
