# IEnumerable vs IQueryable

## Introduction

When you write LINQ in C#, you are usually working with one of two very important interfaces:

- `IEnumerable<T>`
- `IQueryable<T>`

They look similar at first glance, but they solve different problems.

`IEnumerable<T>` is the classic interface for working with in-memory collections. It is the foundation of LINQ to Objects.

`IQueryable<T>` is designed for remote or provider-based queries. It allows the query to be translated into something else, such as SQL, before execution.

Why do both exist?

- `IEnumerable<T>` is simple and universal.
- `IQueryable<T>` is powerful when the data source is not in memory.

Many developers misuse them because the syntax looks almost the same. The danger is that a query that appears to be efficient is actually executed in memory, which can cause performance problems, unnecessary traffic, and poor scalability.

A practical example:

- If you query a `List<Product>` in memory, `IEnumerable<T>` is perfect.
- If you query a database through EF Core, `IQueryable<T>` is usually the better choice.

The key idea is this:

> `IEnumerable<T>` says, “Give me the data and I will process it.”
>
> `IQueryable<T>` says, “Describe the query and let the provider decide how to execute it.”

---

## Big Picture

At a high level, LINQ is a unified querying model in .NET. It can work with:

- In-memory objects
- Databases
- XML
- Remote services
- Custom providers

The two interfaces are the most common entry points.

```mermaid
flowchart LR
    Application --> LINQ
    LINQ --> IEnumerable
    LINQ --> IQueryable
    IEnumerable --> ObjectsInMemory[Objects in Memory]
    IQueryable --> EFCore[EF Core / Provider]
    EFCore --> Database[(Database)]
```

### Why this matters

If you understand these interfaces, you can answer questions like:

- Why does my query run slowly?
- Why is SQL generated for one query but not another?
- Why does `ToList()` change behavior?
- Why does a query appear to work but pull too much data?

---

## LINQ Architecture

LINQ is not just one feature. It is an architecture with multiple providers.

### LINQ to Objects

This works with collections already in memory. The most common example is `List<T>`, `array`, or `HashSet<T>`.

### LINQ to SQL

This provider translates LINQ into SQL for Microsoft SQL Server.

### LINQ to Entities

This is the EF Core style of querying relational data. The provider translates LINQ to SQL for the database engine.

### LINQ Providers

A provider is the component that understands a query shape and knows how to execute it against a given data source.

```mermaid
flowchart TB
    Client[Your C# Code] --> LINQAPI[LINQ API]
    LINQAPI --> Provider[LINQ Provider]
    Provider --> Objects[LINQ to Objects]
    Provider --> Sql[LINQ to SQL]
    Provider --> Entities[LINQ to Entities / EF Core]
    Sql --> Database[(SQL Server)]
    Entities --> Database
```

### The important design principle

`IEnumerable<T>` is the abstraction for in-memory processing.

`IQueryable<T>` is the abstraction for provider-driven query execution.

They are not interchangeable in every scenario.

---

## IEnumerable

### Definition

`IEnumerable<T>` is the base interface for all non-generic collections that can be enumerated.

It lives in the `System.Collections.Generic` namespace.

```csharp
public interface IEnumerable<out T> : IEnumerable
{
    IEnumerator<T> GetEnumerator();
}
```

### What it means

If something implements `IEnumerable<T>`, you can iterate over it with `foreach`.

### Deferred execution

Most LINQ operators on `IEnumerable<T>` are deferred. That means the query is not executed immediately. Instead, the query description is stored and executed when you iterate.

### Uses Delegate

`IEnumerable<T>` LINQ operators usually use delegates such as:

```csharp
Func<T, bool>
```

A delegate is a reference to a method. In practice, it means the provider does not need to inspect the expression structure. It just executes the delegate over objects in memory.

### LINQ to Objects

This is the classic model:

```csharp
var products = new List<Product>
{
    new() { Name = "Laptop", Price = 1200 },
    new() { Name = "Mouse", Price = 30 }
};

var expensiveProducts = products
    .Where(p => p.Price > 100)
    .Select(p => p.Name);

foreach (var name in expensiveProducts)
{
    Console.WriteLine(name);
}
```

### In-memory execution

With `IEnumerable<T>`, the data is already in memory. The query runs by iterating over the objects and applying the logic one by one.

```mermaid
flowchart LR
    List[In-Memory List] --> Enumerator[Enumerator]
    Enumerator --> Filter[Where]
    Filter --> Projection[Select]
    Projection --> Output[Results]
```

### Key takeaway

`IEnumerable<T>` is best when the data is already available locally and you want to process it in memory.

---

## IQueryable

### Definition

`IQueryable<T>` is the interface for queries that can be executed by a provider.

It lives in the `System.Linq` namespace.

```csharp
public interface IQueryable<out T> : IEnumerable<T>, IQueryable
{
    Expression Expression { get; }
    IQueryProvider Provider { get; }
}
```

### Why it exists

It allows LINQ to describe a query in a provider-independent way.

Instead of saying, “run this delegate over my objects,” it says, “here is a query expression that can be translated.”

### Expression Trees

`IQueryable<T>` works with expression trees. An expression tree is a structured representation of code.

### Query Provider

A query provider interprets the expression tree and translates it into something native to the data source.

For EF Core, that usually means SQL.

### SQL Translation

When you use `IQueryable<T>`, the provider can inspect the expression tree and build a database query.

### Deferred execution

Like `IEnumerable<T>`, `IQueryable<T>` is also deferred. The query is not executed immediately. It is built first and executed later when enumerated.

### Example

```csharp
using var context = new ShopDbContext();

var expensiveProducts = context.Products
    .Where(p => p.Price > 100)
    .Select(p => p.Name);

foreach (var name in expensiveProducts)
{
    Console.WriteLine(name);
}
```

If EF Core is the provider, the query may become something like:

```sql
SELECT [p].[Name]
FROM [Products] AS [p]
WHERE [p].[Price] > 100
```

### Key takeaway

`IQueryable<T>` is best when the data source is remote, such as a database, and you want the provider to decide how to execute the query.

---

## Delegate vs Expression Tree

This is one of the most important concepts in LINQ.

### Delegate

A delegate is executable code.

```csharp
Func<Product, bool> predicate = p => p.Price > 100;
```

This means: “run this logic when I evaluate it.”

### Expression Tree

An expression tree is a description of code.

```csharp
Expression<Func<Product, bool>> expression = p => p.Price > 100;
```

This means: “here is the shape of the logic; please inspect and transform it.”

```text
Lambda

x => x.Price > 50

      │

 ┌────┴─────┐

 ▼          ▼

Delegate   Expression Tree

Execute     Describe Code
```

### Comparison table

| Concept | Represents | Executable? | Used by | Typical purpose |
|---|---|---|---|---|
| Delegate | A method reference | Yes | `IEnumerable<T>` | Run logic in memory |
| Expression Tree | A structured query description | No, not directly | `IQueryable<T>` | Translate logic into SQL or another form |

### Architecture view

```mermaid
flowchart TD
    Lambda[Lambda Expression] --> Delegate[Delegate]
    Lambda --> Tree[Expression Tree]
    Delegate --> Execution[Runtime Execution]
    Tree --> Provider[Query Provider]
    Provider --> Translation[SQL / Other Translation]
```

### Why this matters

If you use `IEnumerable<T>`, the runtime executes your predicate directly over objects.

If you use `IQueryable<T>`, the provider can inspect the expression tree and turn it into SQL.

---

## What Happens Under the Hood

The execution pipeline is different depending on the interface.

### For IQueryable

```text
C#

↓

Expression Tree

↓

EF Core / Provider

↓

Query Translation

↓

SQL

↓

Database

↓

Filtered Rows

↓

Application
```

### What each step means

1. You write a LINQ query in C#.
2. The query is converted into an expression tree.
3. The provider examines the tree.
4. It translates the expression into SQL or another format.
5. The database executes the query.
6. The application receives the results.

### For IEnumerable

```text
C#

↓

Delegate

↓

Runtime Executes Over Objects

↓

In-Memory Filtering / Projection

↓

Result
```

There is no SQL translation step because the source is already in memory.

---

## IEnumerable Execution

With `IEnumerable<T>`, the query executes by iterating over objects that are already loaded into memory.

### Flow

```mermaid
flowchart LR
    Source[In-memory collection] --> Enumerator[Enumerator]
    Enumerator --> Where[Where predicate]
    Where --> Select[Select projection]
    Select --> Results[Output]
```

### Example

```csharp
var products = new List<Product>
{
    new() { Name = "Laptop", Price = 1200 },
    new() { Name = "Mouse", Price = 30 }
};

var result = products
    .Where(p => p.Price > 100)
    .Select(p => p.Name);

foreach (var name in result)
{
    Console.WriteLine(name);
}
```

### What happens here

- The list is already in memory.
- `Where` runs over each item.
- Filtering happens in the application process.
- The result is materialized during enumeration.

### Diagram

```text
Memory

┌──────────────────────────┐
│ List<Product>            │
│ Laptop     1200          │
│ Mouse      30            │
└──────────────────────────┘
            │
            ▼
      foreach / iterator
            │
            ▼
     Apply Where logic
            │
            ▼
       Return matches
```

### Important note

The query is not “sent” anywhere. It is executed locally against the in-memory collection.

---

## IQueryable Execution

With `IQueryable<T>`, the query is built as an expression tree first.

### Flow

```mermaid
flowchart LR
    Query[LINQ Query] --> Tree[Expression Tree]
    Tree --> Provider[Query Provider]
    Provider --> SQL[SQL Translation]
    SQL --> Database[(Database)]
    Database --> Results[Result Set]
```

### Example

```csharp
using var context = new ShopDbContext();

var result = context.Products
    .Where(p => p.Price > 100)
    .Select(p => p.Name);

foreach (var name in result)
{
    Console.WriteLine(name);
}
```

### What happens here

- The provider analyzes the expression tree.
- EF Core converts it into SQL.
- The SQL is sent to the database.
- The database returns matching rows.

### Diagram

```text
Application
    │
    ▼
Expression Tree
    │
    ▼
EF Core / Provider
    │
    ▼
SQL Translation
    │
    ▼
Database
    │
    ▼
Rows Returned
```

### Important note

The provider decides how to execute the query. This is why `IQueryable<T>` is powerful for databases.

---

## SQL Generated

A major difference between the two interfaces is the location of execution.

### IEnumerable example

```csharp
var products = new List<Product>
{
    new() { Name = "Laptop", Price = 1200 },
    new() { Name = "Mouse", Price = 30 }
};

var result = products.Where(p => p.Price > 100);
```

There is no SQL generated here because the data is already in memory.

### IQueryable example

```csharp
using var context = new ShopDbContext();

var result = context.Products.Where(p => p.Price > 100);
```

The provider may generate SQL like this:

```sql
SELECT [p].[Name], [p].[Price]
FROM [Products] AS [p]
WHERE [p].[Price] > 100
```

### Why they differ

- `IEnumerable<T>` cannot translate your expression into SQL because it uses delegates.
- `IQueryable<T>` can translate because it uses expression trees and a query provider.

That is the core difference.

---

## Client-side Evaluation

Client-side evaluation means the filtering or transformation occurs in the application process after the data has been fetched.

### Example

```csharp
using var context = new ShopDbContext();

var result = context.Products
    .ToList()
    .Where(p => p.Price > 100);
```

Here, the database returns rows first, then your application filters them in memory.

### Advantages

- Easy to understand
- Flexible for complex logic
- Useful when the filtering cannot be translated to SQL

### Disadvantages

- More memory usage
- More network traffic
- Worse performance on large datasets
- Can cause unexpected database load

### Memory usage

Client-side evaluation often requires loading more data than necessary.

### Performance

If you filter in memory, the database may return many rows that are then discarded by your application.

That is often a serious performance issue.

---

## Server-side Evaluation

Server-side evaluation means the database performs the filtering and transformation.

### Example

```csharp
using var context = new ShopDbContext();

var result = context.Products
    .Where(p => p.Price > 100)
    .ToList();
```

The database handles the filtering.

### Advantages

- Less data transferred over the network
- Better performance for large datasets
- Leverages indexes and SQL optimization
- Lower memory pressure in your app

### Disadvantages

- Not every C# expression can be translated to SQL
- Some logic must be evaluated client-side
- Provider limitations can be surprising

### Performance

Server-side evaluation is usually better for large data sets because the database engine is optimized for filtering and aggregation.

### Network usage

Server-side evaluation reduces network traffic because only relevant rows are returned.

---

## Streaming vs Buffering

These concepts are critical for understanding performance and memory behavior.

### Streaming

Streaming means processing rows one by one as they arrive.

```mermaid
flowchart LR
    Database --> Reader[DataReader]
    Reader --> Row1[Row 1]
    Row1 --> Row2[Row 2]
    Row2 --> Row3[Row 3]
    Row3 --> foreach[foreach]
```

### Buffering

Buffering means reading all rows first and storing them in memory.

```mermaid
flowchart LR
    Database --> Fetch[Fetch ALL Rows]
    Fetch --> List[List<T>]
    List --> foreach[foreach]
```

### Streaming example

```csharp
using var context = new ShopDbContext();

foreach (var product in context.Products.Where(p => p.Price > 100))
{
    Console.WriteLine(product.Name);
}
```

### Buffering example

```csharp
using var context = new ShopDbContext();

var products = context.Products.Where(p => p.Price > 100).ToList();
```

### Why it matters

- Streaming can reduce memory usage.
- Buffering can simplify access and allow multiple iterations.
- But buffering can be expensive for very large result sets.

---

## Deferred Execution

Deferred execution means the query is not run immediately. It is built first and executed later when needed.

### IEnumerable

```csharp
var products = new List<Product>
{
    new() { Name = "Laptop", Price = 1200 },
    new() { Name = "Mouse", Price = 30 }
};

var query = products.Where(p => p.Price > 100);

Console.WriteLine("Query built.");

foreach (var product in query)
{
    Console.WriteLine(product.Name);
}
```

The `Where` call does not run immediately. It executes when you iterate.

### IQueryable

```csharp
using var context = new ShopDbContext();

var query = context.Products.Where(p => p.Price > 100);

Console.WriteLine("Query built.");

foreach (var product in query)
{
    Console.WriteLine(product.Name);
}
```

### What triggers execution?

Execution usually starts when one of the following happens:

- `foreach`
- `ToList()`
- `ToArray()`
- `First()`
- `Single()`
- `Count()`
- `Any()`

### Why this matters

Deferred execution allows LINQ to compose queries elegantly and delay the real work until the result is needed.

---

## Immediate Execution

Some operations force execution immediately.

### Common immediate methods

- `ToList()`
- `ToArray()`
- `First()`
- `Single()`
- `Count()`
- `Any()`

### Example

```csharp
using var context = new ShopDbContext();

var products = context.Products
    .Where(p => p.Price > 100)
    .ToList();
```

`ToList()` executes the query and materializes the results into a list.

### Why they execute immediately

These methods need actual results, not just a description of a query.

For example:

- `First()` needs the first matching item.
- `Count()` needs the actual count.
- `ToList()` needs a concrete collection.

### Important caution

Calling an immediate method too early can change performance behavior. For example, materializing a large result set before applying additional filters may be less efficient.

---

## Connection Pool Warning

When you use `IQueryable<T>` against a database, each query can open and close connections. If you keep a long-running `foreach` over a streaming result, the connection can stay open longer than expected.

### Flow

```mermaid
flowchart LR
    Query[Query] --> Open[Open Connection]
    Open --> Stream[Stream Rows]
    Stream --> Long[Long-running foreach]
    Long --> Connection[Connection Remains Busy]
    Connection --> Pool[Pool Pressure]
```

### Why it matters

A database connection is a limited resource. If you hold a connection open too long, you can reduce throughput and exhaust the connection pool.

### What to watch for

- Long-running `foreach`
- Large result sets
- Repeated queries in a loop
- Materializing too much data

### Why `ToList()` can sometimes be better

`ToList()` materializes results immediately, which may allow the connection to close sooner, depending on the provider and query shape. However, it also uses more memory.

The best approach depends on the scenario.

```text
Streaming
Database -> DataReader -> Row1 -> Row2 -> Row3 -> foreach

Buffering
Database -> Fetch ALL -> List<T> -> foreach
```

---

## Performance Comparison

| Aspect | IEnumerable | IQueryable |
|---|---|---|
| Filtering location | In memory | Database / provider |
| Memory usage | Higher for large sets if materialized | Lower when provider filters early |
| SQL translation | No | Yes, when supported |
| Provider | None | EF Core / LINQ provider |
| Delegate | Yes | No, uses expression tree |
| Expression tree | No | Yes |
| Network usage | Minimal, because data is local | Can be lower when filtering is pushed down |
| Best use cases | Lists, arrays, in-memory collections | Databases and remote data sources |

### Rule of thumb

Use `IEnumerable<T>` for objects already in memory.

Use `IQueryable<T>` when your data source can benefit from provider-driven execution.

---

## Extension Method Signatures

The signatures are a key reason these two interfaces behave differently.

### IEnumerable signature

```csharp
Where(IEnumerable<T>, Func<T, bool>)
```

This overload accepts a delegate.

That means the LINQ operator receives executable logic and applies it directly.

### IQueryable signature

```csharp
Where(IQueryable<T>, Expression<Func<T, bool>>)
```

This overload accepts an expression tree.

That means the query provider can inspect the logic and translate it.

### Why the difference matters

The same LINQ method name can behave differently because the overload chosen depends on the interface.

```csharp
var products = new List<Product>();

products.Where(p => p.Price > 100); // uses IEnumerable overload
```

```csharp
using var context = new ShopDbContext();

context.Products.Where(p => p.Price > 100); // uses IQueryable overload
```

---

## Common Mistakes

Here are some of the most common mistakes developers make with these interfaces.

### 1. Using `IEnumerable<T>` accidentally with EF Core

This can force client-side evaluation and pull too much data from the database.

### 2. Calling `ToList()` too early

Materializing too early can defeat the benefits of server-side filtering.

### 3. Returning `IEnumerable<T>` from a repository when `IQueryable<T>` would be better

The repository should often preserve queryability until the application is ready to execute it.

### 4. Mixing client-side and server-side evaluation

This can create confusing behavior and unexpected SQL.

### 5. Performing multiple enumerations over the same query

Each enumeration may trigger re-execution and repeated work.

### 6. Assuming all LINQ methods are translated to SQL

Not every operation can be translated.

### 7. Filtering after materializing too much data

This can create severe performance issues.

### 8. Using `ToList()` just because the code is simpler

Simplicity is not always the best performance choice.

### 9. Ignoring the cost of network round trips

Database round trips can dominate the runtime.

### 10. Not understanding deferred execution

Developers often expect a query to run immediately when it is declared.

### 11. Using `First()` or `Single()` when `FirstOrDefault()` or `SingleOrDefault()` would be more appropriate

This can cause exceptions and reduce resilience.

### 12. Building complex projection logic in memory

This can be much slower than allowing the provider to do the work.

---

## Best Practices

Here are practical guidelines that will help you write better LINQ code.

1. Use `IEnumerable<T>` for in-memory collections.
2. Use `IQueryable<T>` for database-backed data.
3. Keep the query shape simple and readable.
4. Let the provider do as much work as possible.
5. Prefer server-side filtering when the data source supports it.
6. Avoid pulling unnecessary rows.
7. Use projection to select only the needed columns.
8. Keep business logic near the service layer, not deep inside the database query.
9. Use `AsNoTracking()` where appropriate for read-only scenarios in EF Core.
10. Be careful with `ToList()` and `ToArray()`.
11. Avoid multiple enumerations of the same query if it is expensive.
12. Understand which operators are translated and which are not.
13. Test performance with realistic data sizes.
14. Watch for client-side evaluation warnings.
15. Prefer `Any()` over `Count() > 0` when you only need to know if something exists.
16. Keep query composition explicit and easy to follow.
17. Use meaningful variable names.
18. Use projections to reduce memory traffic.
19. Understand the provider you are using.
20. Measure before and after changes.

> A good rule is: “Let the database filter data if it can, and only move the rest into memory when you truly need it.”

---

## Interview Questions

Here are 20 interview questions and complete answers.

### 1. What is the difference between `IEnumerable<T>` and `IQueryable<T>`?

`IEnumerable<T>` works with in-memory collections and uses delegates. `IQueryable<T>` works with provider-based queries and uses expression trees.

### 2. Which interface is used by LINQ to Objects?

`IEnumerable<T>`.

### 3. Which interface is used by EF Core?

`IQueryable<T>`.

### 4. What is deferred execution?

It means the query is not executed immediately; it runs when the result is enumerated.

### 5. What is an expression tree?

It is a data structure that represents code in a tree form and can be inspected by a provider.

### 6. What is a delegate?

A delegate is a reference to a method that can be invoked at runtime.

### 7. Why does `IQueryable<T>` support SQL translation?

Because it uses expression trees and a query provider that can inspect and translate the expression.

### 8. Why can `IEnumerable<T>` be slower for large datasets?

Because it processes the data in memory and may pull much more data than required.

### 9. What is client-side evaluation?

It is evaluation that happens in the application after the data has been fetched.

### 10. What is server-side evaluation?

It is evaluation that happens in the database or provider.

### 11. What happens when you call `ToList()`?

It forces immediate execution and materializes the results into a list.

### 12. What is the difference between `Where` on `IEnumerable<T>` and `IQueryable<T>`?

The former uses a `Func<T, bool>` delegate, while the latter uses an `Expression<Func<T, bool>>`.

### 13. Why is `IQueryable<T>` better for databases?

Because it allows query translation, better performance, and less data transfer.

### 14. When should you use `IEnumerable<T>`?

When the data is already in memory and you want simple in-memory processing.

### 15. When should you use `IQueryable<T>`?

When the data source is remote and the provider can translate the query.

### 16. What is the danger of using `IEnumerable<T>` with EF Core?

It may trigger client-side evaluation and load unnecessary records.

### 17. Why can `ToList()` sometimes be useful?

It can simplify iteration and help release the connection sooner in some scenarios.

### 18. What is buffering?

Buffering means loading all rows before processing them.

### 19. What is streaming?

Streaming means processing rows one by one as they come in.

### 20. What is the most important mental model to remember?

`IEnumerable<T>` processes data in memory. `IQueryable<T>` describes a query for a provider to execute.

---

## Summary

`IEnumerable<T>` and `IQueryable<T>` are both essential in LINQ, but they serve different purposes.

- Use `IEnumerable<T>` for in-memory collections.
- Use `IQueryable<T>` for provider-driven queries such as EF Core.
- Remember that `IEnumerable<T>` uses delegates and executes in memory.
- Remember that `IQueryable<T>` uses expression trees and can be translated into SQL.
- Understanding this distinction is one of the most important skills in modern .NET development.

If you master this difference, you will write better queries, avoid many performance pitfalls, and become much more effective in real-world .NET applications.
