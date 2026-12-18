# Composite

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Bridge](../../Structural/Bridge) · [Decorator →](../../Structural/Decorator)</sub>

<a href="https://www.youtube.com/watch?v=MdeWBjWQk5A&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/MdeWBjWQk5A/maxresdefault.jpg" width="560" alt="Watch the lesson: Composite in C# Explained: Bundles Inside Bundles, One Simple Total"></a>

▶ **Watch the lesson:** [Composite in C# Explained: Bundles Inside Bundles, One Simple Total](https://www.youtube.com/watch?v=MdeWBjWQk5A&list=PLOjjg95H4i1g)

A cart with a bundle inside a bundle shows a total that's 70 too low. We run real code with that bug, see why type checks that look one level deep missed it, and fix it with the Composite pattern: single items and bundles share one interface, and a bundle's price is the sum of its children, at any depth. Then the safety-or-transparency choice and what can go wrong with trees. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Cart`](before/Cart) | The program with the bug, as the video starts: the cart code checks what each item is |
| [`after/Cart`](after/Cart) | The fix: a bundle is an item made of items |
| [`Composite.Tests`](Composite.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Cart
dotnet run
cd ../..

cd after/Cart
dotnet run
cd ../..
```

## Test it

```
dotnet test Composite.Tests
```

## Try it yourself

1. Reproduce the bug: a nested bundle that a one-level loop skips.
2. Give Product and Bundle one ICartItem interface; make a bundle's price the sum of its items.
3. Nest bundles three deep, and check the total.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Bridge](../../Structural/Bridge) · [Decorator →](../../Structural/Decorator)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
