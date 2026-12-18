# Visitor

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Template Method](../../Behavioral/Template)</sub>

<a href="https://www.youtube.com/watch?v=d9HMX5tBcxc&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/d9HMX5tBcxc/maxresdefault.jpg" width="560" alt="Watch the lesson: Visitor in C# Explained: Let the Compiler Find the Case You Forgot"></a>

▶ **Watch the lesson:** [Visitor in C# Explained: Let the Compiler Find the Case You Forgot](https://www.youtube.com/watch?v=d9HMX5tBcxc&list=PLOjjg95H4i1g)

We start selling speakers; tax is right, but shipping comes out free. We run real code with that bug, see why C# can't warn about a missing case in an open class hierarchy, and fix it with the Visitor pattern: one class for each operation, with one Visit method for each kind of item, so a missing case is a build error. Then double dispatch, the visitor's trade-off, and when pattern matching is the better choice. The last lecture of the series, with three interview questions at the end.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Basket`](before/Basket) | The program with the bug, as the video starts: each operation checks the item's type |
| [`after/Basket`](after/Basket) | The fix: one visitor for each operation |
| [`Visitor.Tests`](Visitor.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Basket
dotnet run
cd ../..

cd after/Basket
dotnet run
cd ../..
```

## Test it

```
dotnet test Visitor.Tests
```

## Try it yourself

1. Reproduce the bug: a shipping switch that falls through to a default for speakers.
2. Add `IItemVisitor<T>`, an Accept method on each item, and TaxVisitor and ShippingVisitor.
3. Delete one Visit method, and read the build error. Then add a LabelVisitor.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Template Method](../../Behavioral/Template)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
