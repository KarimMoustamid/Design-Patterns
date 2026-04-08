// ============================================================================
// THREAD-SAFE SINGLETON WITH DOUBLE-CHECKED LOCKING
// ============================================================================
//
// In multi-threaded code, multiple threads can try to create the singleton
// at the same time. This implementation keeps order using:
// - lock: exclusive access while creating the instance,
// - volatile: visibility/safe-publication guarantees for _instance,
// - double-checked locking: fast reads after initialization.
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
        // Think of 'volatile' as the "truth-teller" for _instance.
        //
        // It tells the runtime/CPU that this field must not be treated like a
        // normal cache-friendly variable in ways that hide updates between threads.
        //
        // Why it matters:
        // - Visibility: when one thread writes _instance, other threads can observe
        //   that latest value instead of reading stale cached data.
        // - Ordering/safe publication: threads that see a non-null _instance should
        //   observe it as correctly initialized for this pattern.
        //
        // Common misconception:
        // volatile does NOT make code mutually exclusive and does NOT remove the
        // need for locking or the second null check. It only addresses visibility
        // and ordering concerns around reading/writing this field.
        private static volatile ThreadSafeSingleton _instance;

        // Think of this as the "key" to a one-person room.
        // Only the thread holding this lock can execute the critical section.
        private static readonly object _lock = new object();

        private ThreadSafeSingleton()
        {
            Console.WriteLine("ThreadSafeSingleton instance created");
        }

        /// <summary>
        /// Double-checked locking = performance + safety.
        ///
        /// Why check twice?
        /// 1. First check (outside lock) for performance:
        ///    After startup, _instance is usually already created, so this fast path
        ///    returns immediately without paying lock overhead.
        ///
        /// 2. Lock for exclusive access:
        ///    If _instance is null, enter a lock so only one thread can attempt
        ///    initialization at that time.
        ///
        /// 3. Second check (inside lock) for correctness:
        ///    While this thread was waiting for the lock, another thread may have
        ///    already created the instance. Re-checking prevents duplicate creation.
        ///
        /// 4. Create only if still null:
        ///    This preserves Singleton semantics (exactly one instance).
        ///
        /// Mental model:
        /// - lock => "who is allowed to initialize right now?"
        /// - volatile => "do all threads see the same up-to-date _instance value?"
        /// </summary>
        public static ThreadSafeSingleton Instance
        {
            get
            {
                // FIRST CHECK (fast path):
                // If instance already exists, return immediately (no lock).
                if (_instance == null)
                {
                    // LOCK (critical section):
                    // Only one thread at a time can run initialization logic here.
                    lock (_lock)
                    {
                        // SECOND CHECK (safety check):
                        // Another thread could have created _instance while this
                        // thread was waiting to acquire the lock.
                        if (_instance == null)
                        {
                            // Initialize once.
                            _instance = new ThreadSafeSingleton();
                        }
                    }
                }

                // At this point, _instance is guaranteed to be initialized.
                return _instance;
            }
        }

        public void PrintMessage()
        {
            Console.WriteLine($"ThreadSafeSingleton says: Hello from {GetHashCode()}");
        }
    }
}
