// ============================================================================
// EAGER SINGLETON IMPLEMENTATION
// ============================================================================
//
// This implementation creates the Singleton instance immediately when the
// class is first loaded (eager initialization) rather than waiting for first
// access (lazy initialization).
//
// THREAD-SAFETY: YES - Guaranteed by CLR. The CLR ensures static constructors
// run exactly once per AppDomain before any static members are accessed.
// This guarantee is part of the C# language specification.
//
// PERFORMANCE: Very fast after initialization. First access is atomic. No
// checks needed on every access.
//
// INITIALIZATION TIMING: Instance is created when the class is first referenced,
// which happens before Instance property is accessed. This means the instance
// exists in memory from that point onward.
//
// USE CASE: 
// - When the Singleton is almost certainly needed (will be used in most application runs)
// - When initialization is quick and lightweight
// - When you want absolute simplicity with CLR-guaranteed thread-safety
// - Drawback: Instance is created even if never used (inefficient for rarely-used Singletons)
//
// COMPARISON WITH LAZY:
// - Eager: Instance created at class load time, always in memory
// - Lazy: Instance created at first access, only if needed
// - Both are equally thread-safe due to CLR guarantees
//
// ============================================================================

using System;

namespace SingletonPatterns
{
    /// <summary>
    /// A thread-safe Singleton using eager initialization via static constructor.
    /// 
    /// Thread-safety is guaranteed by the CLR's handling of static constructors.
    /// </summary>
    public class EagerSingleton
    {
        // The instance is created right here, before any code can access it
        // This is eager initialization - the instance exists as soon as the
        // class is loaded, regardless of whether it will be used.
        private static readonly EagerSingleton _instance = new EagerSingleton();

        // Explicit static constructor marks that we're doing eager initialization
        // CLR guarantees this runs exactly once before any static members are accessed
        // This guarantee ensures thread-safety without explicit locking
        static EagerSingleton()
        {
        }

        private EagerSingleton()
        {
            Console.WriteLine("EagerSingleton instance created");
        }

        /// <summary>
        /// Access point is trivial - instance already exists, just return it.
        /// </summary>
        public static EagerSingleton Instance
        {
            get { return _instance; }
        }

        public void PrintMessage()
        {
            Console.WriteLine($"EagerSingleton says: Hello from {GetHashCode()}");
        }
    }
}
