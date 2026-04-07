# Singleton Pattern in C# - Complete Guide

A **Singleton** is a creational design pattern that restricts the instantiation of a class to a single object. It ensures that only one instance of the class exists throughout the application's lifetime and provides a global point of access to it.

## When to Use Singleton

✓ **Good use cases:**
- Configuration managers (read-only settings)
- Logger instances
- Database connection pools
- Caches
- Thread pools
- File managers

✗ **Poor use cases (avoid!):**
- Business logic objects (testability issues)
- General-purpose data holders (global state antipattern)
- When you need multiple instances or variations

## Implementation Variants

### 1. Basic Singleton ❌

**File:** `01_BasicSingleton.cs`

**Concept:** The simplest possible Singleton - just a static field and private constructor.

```csharp
private static BasicSingleton _instance;
public static BasicSingleton Instance
{
    get
    {
        if (_instance == null)
            _instance = new BasicSingleton();
        return _instance;
    }
}
```

**Thread-Safety:** ❌ **NOT thread-safe**

**Issues:**
- Race condition if multiple threads access `Instance` simultaneously
- Both threads might enter the check before either creates the instance
- Results in multiple instances, violating Singleton contract

**When to use:** Never in production. For educational purposes only.

**Performance:** Fast access once created (no locking).

---

### 2. Thread-Safe Singleton (Double-Checked Locking) ✓

**File:** `02_ThreadSafeSingleton.cs`

**Concept:** Uses a lock to protect instance creation, but only locks on first access (double-checked locking).

```csharp
private static volatile ThreadSafeSingleton _instance;
private static readonly object _lock = new object();

public static ThreadSafeSingleton Instance
{
    get
    {
        if (_instance == null)  // First check (no lock)
        {
            lock (_lock)
            {
                if (_instance == null)  // Second check (with lock)
                    _instance = new ThreadSafeSingleton();
            }
        }
        return _instance;
    }
}
```

**Thread-Safety:** ✓ **YES - completely thread-safe**

**Key Details:**
- **Volatile keyword:** Critical! Prevents compiler optimizations that could break thread-safety
- **Double-check:** First check avoids lock overhead on subsequent accesses
- **Lock object:** Protects the initialization window

**Advantages:**
- Thread-safe without excessive locking overhead
- Good performance after initialization

**Disadvantages:**
- Complex to understand (requires knowledge of volatile, locking, and race conditions)
- Easy to get wrong (forgetting volatile is a common bug)
- More boilerplate than modern approaches

**When to use:** When you must support older .NET versions (pre-.NET 4.0) or have specific locking requirements.

**Performance:** Good - only locks on first access.

---

### 3. Lazy<T> Singleton (Modern Recommended) ✅ BEST

**File:** `03_LazySingleton.cs`

**Concept:** Uses the `System.Lazy<T>` class which handles all thread-safety and lazy initialization internally.

```csharp
private static readonly Lazy<LazySingleton> _instance =
    new Lazy<LazySingleton>(() => new LazySingleton());

public static LazySingleton Instance
{
    get { return _instance.Value; }
}
```

**Thread-Safety:** ✓ **YES - guaranteed by Lazy<T>**

**Why it's best:**
- Cleaner, more readable code
- No need to understand volatile or double-checked locking
- Thread-safe by default
- Better performance (optimized internally by CLR)
- Exception handling: If creation fails, Lazy<T> retries on next access
- Standard .NET class designed for exactly this purpose

**Advantages:**
- Simplest, cleanest code
- Production-standard approach
- Modern best practice
- Easy to understand and maintain
- Built specifically for this pattern

**Disadvantages:** Requires .NET 4.0 or later (available since 2010).

**When to use:** **99% of production code** - this is the recommended default.

**Performance:** Excellent - lazy initialization with minimal overhead.

---

### 4. Eager Singleton (Static Constructor) ✓

**File:** `04_EagerSingleton.cs`

**Concept:** Creates the instance immediately when the class is first loaded, not on first access.

```csharp
private static readonly EagerSingleton _instance = new EagerSingleton();

static EagerSingleton()
{
}

public static EagerSingleton Instance
{
    get { return _instance; }
}
```

**Thread-Safety:** ✓ **YES - guaranteed by CLR**

**Why it's thread-safe:**
- C# language spec guarantees that static constructors run exactly once per AppDomain
- The CLR ensures thread-safe initialization of static fields
- No explicit locking needed

**Advantages:**
- Thread-safe without any explicit synchronization code
- Simple and clear intent
- Fast access (instance already exists)
- CLR-level guarantee of thread-safety

**Disadvantages:**
- Instance is created even if never used (memory waste)
- Instance exists from application startup
- Less flexible than Lazy<T>

**When to use:**
- When you know the Singleton will almost certainly be used
- When initialization cost is negligible
- When you prefer simplicity over efficiency

**Performance:** Very fast after class load (no checks needed).

---

## Comparison Table

| Aspect | Basic | Double-Checked Lock | Lazy<T> | Eager |
|--------|-------|-------------------|---------|-------|
| **Thread-Safe** | ❌ No | ✓ Yes | ✓ Yes | ✓ Yes |
| **Lazy Init** | ✓ Yes | ✓ Yes | ✓ Yes | ❌ No |
| **Code Complexity** | Simple | Complex | Simple | Simple |
| **First Access Speed** | Fast | Slow (lock) | Slow (lock) | Fast |
| **Subsequent Access** | Fast | Fast | Fast | Fast |
| **Exception Handling** | N/A | Fails | Retries | N/A |
| **Production Ready** | ❌ No | ✓ Yes | ✓ **BEST** | ✓ Yes |
| **Recommended** | No | Legacy | **RECOMMENDED** | Specific cases |
| **.NET Requirement** | Any | Any | 4.0+ | Any |

---

## Detailed Example Walkthrough

### Using the Lazy<T> Singleton (Recommended)

```csharp
public class Logger
{
    private static readonly Lazy<Logger> _instance =
        new Lazy<Logger>(() => new Logger());

    private Logger()
    {
        Console.WriteLine("Logger initialized");
    }

    public static Logger Instance => _instance.Value;

    public void Log(string message)
    {
        Console.WriteLine($"[LOG] {message}");
    }
}

// Usage:
public class Program
{
    public static void Main()
    {
        // First access - creates instance
        Logger.Instance.Log("Application started");  // Prints "Logger initialized" + "[LOG] Application started"

        // Second access - returns same instance
        Logger.Instance.Log("Processing data");      // Prints "[LOG] Processing data" only
    }
}
```

---

## Common Pitfalls

### ❌ Pitfall 1: Forgetting `volatile` in double-checked locking
```csharp
private static Singleton _instance;  // WRONG - missing volatile!
```
The compiler or CPU might optimize this away, breaking thread-safety.

**Fix:** Always use `volatile`:
```csharp
private static volatile Singleton _instance;  // CORRECT
```

### ❌ Pitfall 2: Making Instance property non-thread-safe
```csharp
public static Singleton Instance { get; set; }  // WRONG - public setter!
```
Someone could assign a different instance, violating the pattern.

**Fix:** Use private setter or read-only property:
```csharp
public static Singleton Instance { get; private set; }
```

### ❌ Pitfall 3: Allowing subclassing
```csharp
public class Singleton { }  // WRONG - can be subclassed!
```
Someone could subclass it and create multiple derived instances.

**Fix:** Seal the class:
```csharp
public sealed class Singleton { }
```

### ❌ Pitfall 4: Overcomplicating it
```csharp
// Don't do this - use Lazy<T> instead!
private static volatile Singleton _instance;
private static readonly object _lock = new object();
...
```
Use `Lazy<T>` to avoid manual synchronization complexity.

---

## Testing Singletons

**Challenge:** Singletons are hard to unit test because they maintain global state.

**Solution:** Use dependency injection instead:

```csharp
// Instead of this:
var result = Singleton.Instance.DoSomething();  // Hard to test

// Do this:
public class Service
{
    private readonly ILogger _logger;
    
    public Service(ILogger logger)
    {
        _logger = logger;
    }
    
    public void DoSomething()
    {
        _logger.Log("Doing something");
    }
}

// In tests, inject a mock:
var mockLogger = new Mock<ILogger>();
var service = new Service(mockLogger);
service.DoSomething();
```

**Key principle:** Use Singleton pattern sparingly. Prefer dependency injection.

---

## Summary

**Quick Decision Guide:**

1. **Need a Singleton in production code?** → Use **`Lazy<T>`** (file 03)
2. **Need thread-safety without Lazy?** → Use **double-checked locking** (file 02)
3. **Learning the pattern?** → Study all approaches (files 01-04)
4. **Must support pre-.NET 4.0?** → Use **double-checked locking** (file 02)
5. **Certain instance needed at startup?** → Use **Eager** (file 04)

---

## Files in This Practice Set

1. **01_BasicSingleton.cs** - Understand the core concept and why it fails under concurrency
2. **02_ThreadSafeSingleton.cs** - Learn double-checked locking and volatile keyword
3. **03_LazySingleton.cs** - Modern, recommended approach using Lazy<T>
4. **04_EagerSingleton.cs** - Eager initialization with CLR-guaranteed thread-safety
5. **05_Demonstrations.cs** - Runnable console application showing each variant in action
6. **README.md** - This comprehensive guide

---

## Further Reading

- **Design Patterns: Elements of Reusable Object-Oriented Software** by Gang of Four
- **Effective C#** by Bill Wagner (covers Lazy<T> and thread-safety)
- Microsoft Docs: [Lazy<T> Class](https://docs.microsoft.com/en-us/dotnet/api/system.lazy-1)
