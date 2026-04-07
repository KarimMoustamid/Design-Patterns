// ============================================================================
// BASIC SINGLETON IMPLEMENTATION
// ============================================================================
// 
// This is the simplest Singleton pattern implementation. It demonstrates the
// core concept: ensure only one instance of a class exists and provide a
// global access point to it.
//
// THREAD-SAFETY: NOT thread-safe! This implementation has a critical race
// condition if multiple threads access Instance simultaneously before it's
// fully initialized. Do NOT use in multi-threaded environments.
//
// USE CASE: Educational purposes only. Never use in production code that
// might be called from multiple threads.
//
// ============================================================================

using System;

namespace SingletonPatterns
{
    /// <summary>
    /// A naive Singleton implementation that introduces the core concept
    /// but is unsafe for concurrent access.
    /// </summary>
    public class BasicSingleton
    {
        // Static instance - only one will ever exist
        private static BasicSingleton _instance;

        // Private constructor prevents instantiation from outside the class
        private BasicSingleton()
        {
            Console.WriteLine("BasicSingleton instance created");
        }

        /// <summary>
        /// Public access point to get the Singleton instance.
        /// 
        /// RACE CONDITION: If two threads enter this method simultaneously before
        /// _instance is assigned, both will see _instance == null and both will
        /// create instances. This is the critical flaw in this approach.
        /// </summary>
        public static BasicSingleton Instance
        {
            get
            {
                if (_instance == null)
                {
                    // UNSAFE: Multiple threads can pass this check simultaneously
                    _instance = new BasicSingleton();
                }
                return _instance;
            }
        }

        public void PrintMessage()
        {
            Console.WriteLine($"BasicSingleton says: Hello from {GetHashCode()}");
        }
    }
}
