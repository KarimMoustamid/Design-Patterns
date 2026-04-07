// ============================================================================
// LAZY<T> SINGLETON IMPLEMENTATION (MODERN RECOMMENDED APPROACH)
// ============================================================================
//
// This is the recommended production approach for Singletons in modern C#.
// It leverages the System.Lazy<T> class which handles all thread-safety
// concerns elegantly and efficiently.
//
// THREAD-SAFETY: YES - Guaranteed by the Lazy<T> class internals. Thread-safe
// without explicit locking. The CLR manages synchronization transparently.
//
// PERFORMANCE: Excellent - Lazy initialization (instance created on first access)
// with minimal overhead. No constant locking like double-checked locking.
//
// USE CASE: Recommended for almost all production scenarios. Cleaner, simpler,
// more maintainable than manual locking. Modern best practice.
//
// ADVANTAGE OVER DOUBLE-CHECKED LOCKING:
// - No need to worry about volatile keyword or lock semantics
// - Cleaner, more readable code
// - Better performance (optimized internally by CLR)
// - Exception handling: If creation throws, Lazy re-attempts on next access
// ============================================================================

using System;

namespace SingletonPatterns
{
    /// <summary>
    /// A thread-safe, lazy-loaded Singleton using Lazy<T>.
    /// 
    /// This is the modern, recommended way to implement Singleton in C#.
    /// </summary>
    public class LazySingleton
    {
        // Lazy<T> handles all thread-safety and lazy initialization for us
        // 
        // How it works:
        // - Lazy<T> only creates the instance when Value is first accessed
        // - Thread-safe creation is handled internally (no locks needed in our code)
        // - Subsequent accesses just return the already-created instance
        //
        // This is equivalent to double-checked locking but without the complexity
        // and without needing to understand volatile semantics.
        private static readonly Lazy<LazySingleton> _instance =
            new Lazy<LazySingleton>(() => new LazySingleton());

        private LazySingleton()
        {
            Console.WriteLine("LazySingleton instance created");
        }

        /// <summary>
        /// Access point is extremely simple and clean.
        /// Lazy<T> manages all the thread-safety details internally.
        /// </summary>
        public static LazySingleton Instance
        {
            get { return _instance.Value; }
        }

        public void PrintMessage()
        {
            Console.WriteLine($"LazySingleton says: Hello from {GetHashCode()}");
        }
    }
}
