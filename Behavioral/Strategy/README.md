# Strategy

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← State](../../Behavioral/State) · [Template Method →](../../Behavioral/Template)</sub>

<a href="https://www.youtube.com/watch?v=q2sfsntsJ2U&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/q2sfsntsJ2U/maxresdefault.jpg" width="560" alt="Watch the lesson: Strategy in C# Explained: Swap the Rule, Not the Code"></a>

▶ **Watch the lesson:** [Strategy in C# Explained: Swap the Rule, Not the Code](https://www.youtube.com/watch?v=q2sfsntsJ2U&list=PLOjjg95H4i1g)

A new overnight shipping option went live, and it was free, by accident. We run real code with that bug, see how a default branch in a switch swallowed the missing price, and fix it with the Strategy pattern: each option is a class with its own price rule, so an option can't exist without one. Then when a lambda is enough, and the strategies in .NET sorting and LINQ. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Shipping`](before/Shipping) | The program with the bug, as the video starts: one method with every rule |
| [`after/Shipping`](after/Shipping) | The fix: each option is its own strategy |
| [`extended/Shipping`](extended/Shipping) | The fix, with the new request added: the same-day request (one new class, one more item) |
| [`Strategy.Tests`](Strategy.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Shipping
dotnet run
cd ../..

cd after/Shipping
dotnet run
cd ../..

cd extended/Shipping
dotnet run
cd ../..
```

## Test it

```
dotnet test Strategy.Tests
```

## Try it yourself

1. Reproduce the bug: an option on the menu that the switch doesn't know.
2. Make IShippingOption, one class for each option, and a Checkout that uses whichever it's given.
3. Add same-day delivery with one class.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← State](../../Behavioral/State) · [Template Method →](../../Behavioral/Template)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
