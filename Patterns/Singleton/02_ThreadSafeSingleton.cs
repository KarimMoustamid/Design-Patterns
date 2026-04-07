// ============================================================================
// THREAD-SAFE SINGLETON WITH DOUBLE-CHECKED LOCKING
// ============================================================================
//
// This implementation fixes the thread-safety issues of BasicSingleton by
// using a lock to protect the instance creation. However, locking every
// access is expensive, so this uses "double-checked locking" to minimize
// the performance impact.
//
// THREAD-SAFETY: YES - Thread-safe through lock-based synchronization and
// the 'volatile' keyword.
//
// PERFORMANCE: Good balance - only uses lock on first access. Once created,
// Instance property reads are fast (just a null check against volatile field).
//
// USE CASE: Production code where Singleton creation might be expensive and
// you want to minimize locking overhead. Good for most multi-threaded scenarios.
//
// ============================================================================

using System;

namespace SingletonPatterns
{
    /// <summary>
    /// A thread-safe Singleton using double-checked locking pattern.
    /// </summary>
    public class ThreadSafeSingleton
    {
        // The 'volatile' keyword is critical here!
        //
        // Why volatile?
        // - Prevents the compiler from optimizing away the second null check
        // - Ensures all threads see the most current value
        // - Guarantees that assignments to _instance are visible to all threads
        //
        // Without 'volatile', a thread might cache the null value and skip the
        // lock even though another thread is in the process of creating the instance.
        private static volatile ThreadSafeSingleton _instance;

        // Synchronization object for locking
        private static readonly object _lock = new object();

        private ThreadSafeSingleton()
        {
            Console.WriteLine("ThreadSafeSingleton instance created");
        }

        /// <summary>
        /// Double-checked locking pattern:
        /// 1. First check (outside lock): Fast exit if instance already exists
        /// 2. Lock acquisition: Prevent multiple threads from creating instances
        /// 3. Second check (inside lock): Verify no other thread created it while waiting
        /// 4. Create instance if still null
        /// </summary>
        public static ThreadSafeSingleton Instance
        {
            get
            {
                // FIRST CHECK (outside lock) - fast path for existing instance
                if (_instance == null)
                {
                    // LOCK: Only acquired when instance is null (first access)
                    lock (_lock)
                    {
                        // SECOND CHECK (inside lock) - defensive check
                        // Another thread might have created the instance while this thread
                        // was waiting for the lock
                        if (_instance == null)
                        {
                            _instance = new ThreadSafeSingleton();
                        }
                    }
                }
                return _instance;
            }
        }

        public void PrintMessage()
        {
            Console.WriteLine($"ThreadSafeSingleton says: Hello from {GetHashCode()}");
        }
    }
}
