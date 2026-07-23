# Expression Trees in C#

> Understanding how LINQ providers like Entity Framework Core translate C# code into SQL.

---

# What are Expression Trees?

An **Expression Tree** is a data structure that represents C# code as an object graph instead of executable code.

Instead of executing immediately, the code is stored as **data** that can later be:

- Read
- Analyzed
- Modified
- Combined
- Translated
- Compiled into executable code

Think of it as:

```
Code ➜ Data
```

rather than

```
Code ➜ Execute
```

---

# Why are Expression Trees important?

Expression Trees are the foundation of many .NET technologies, including:

- Entity Framework Core
- LINQ Providers
- Dynamic Query Builders
- OData
- GraphQL
- AutoMapper
- Rule Engines

Without Expression Trees, EF Core would never be able to generate SQL from LINQ queries.

---

# Func vs Expression

## Func

A `Func` stores executable code.

```csharp
Func<int, bool> isEven = num => num % 2 == 0;
```

The delegate can be executed immediately.

```csharp
isEven(10);
```

---

## Expression

An Expression stores a description of the code.

```csharp
Expression<Func<int, bool>> isEven =
    num => num % 2 == 0;
```

It **cannot** be executed directly.

Instead, it produces an Expression Tree describing the lambda.

To execute it:

```csharp
var func = isEven.Compile();

func(10);
```

---

# Delegate vs Expression

| Delegate | Expression Tree |
|-----------|-----------------|
| Executable code | Description of code |
| Runs immediately | Represents code as data |
| Used by IEnumerable | Used by IQueryable |
| Cannot be analyzed | Can be inspected and modified |

---

# IEnumerable vs IQueryable

```text
IEnumerable
        │
        ▼
Delegate (Func)
        │
Execute in Memory
```

```text
IQueryable
        │
        ▼
Expression Tree
        │
Translate
        │
SQL
```

---

# Expression Tree Architecture

Every expression tree is built from nodes.

Common node types include:

- LambdaExpression
- ParameterExpression
- ConstantExpression
- BinaryExpression
- MemberExpression
- MethodCallExpression

Example:

```csharp
num => num % 2 == 0
```

Produces a tree similar to:

```
Lambda
│
├── Parameter
│      num
│
└── Equal
       │
       ├── Modulo
       │      │
       │      ├── num
       │      └── 2
       │
       └── 0
```

> Insert the architecture diagram here.

---

# Reading an Expression Tree (Decomposition)

Given

```csharp
Expression<Func<int,bool>> expression =
    num => num < 0;
```

We can inspect it.

Extract the parameter:

```csharp
expression.Parameters[0]
```

Extract the body:

```csharp
(BinaryExpression)expression.Body
```

Extract left operand:

```csharp
operation.Left
```

Extract right operand:

```csharp
operation.Right
```

This process is called **Decomposition**.

> Insert the decomposition diagram here.

---

# Building an Expression Tree (Construction)

Expression Trees can also be built manually.

Instead of writing

```csharp
num => num % 2 == 0
```

we create every node ourselves.

Typical steps:

1. Create parameters
2. Create constants
3. Create binary expressions
4. Build the lambda
5. Compile it

Example factory methods:

```csharp
Expression.Parameter()
Expression.Constant()
Expression.Modulo()
Expression.Equal()
Expression.Lambda()
```

This process is called **Construction**.

---

# Construction vs Decomposition

| Construction | Decomposition |
|--------------|---------------|
| Build an Expression Tree | Read an existing Expression Tree |
| Uses `Expression.*` factory methods | Uses `Body`, `Parameters`, `Left`, `Right` |
| Produces code dynamically | Analyzes existing code |

---

# Real-world Use Cases

Expression Trees are commonly used for:

- Dynamic filtering
- Dynamic sorting
- Search engines
- Generic repositories
- Rule engines
- OData
- GraphQL
- Entity Framework Core

Example:

```
GET /users?filter=Age gt 20
```

A query engine parses the filter, builds an Expression Tree, and EF Core translates it into SQL.

---

# Key Takeaways

- Expression Trees represent **code as data**.
- `Func` executes code.
- `Expression<Func<T>>` describes code.
- Expression Trees can be **read**, **modified**, or **generated** dynamically.
- `IQueryable` relies on Expression Trees to translate LINQ into SQL.
- `Compile()` converts an Expression Tree into executable code.

---

# References

- System.Linq.Expressions
- LINQ
- Entity Framework Core