# Facade

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Decorator](../../Structural/Decorator) · [Flyweight →](../../Structural/Flyweight)</sub>

<a href="https://www.youtube.com/watch?v=EbnvQcjtMvU&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/EbnvQcjtMvU/maxresdefault.jpg" width="560" alt="Watch the lesson: Facade in C# Explained: One Simple Front for a Complicated Checkout"></a>

▶ **Watch the lesson:** [Facade in C# Explained: One Simple Front for a Complicated Checkout](https://www.youtube.com/watch?v=EbnvQcjtMvU&list=PLOjjg95H4i1g)

A customer orders a mug on our mobile app; we take their money, then find out it's out of stock. We run real code with that bug, see how two apps calling four services in different orders caused it, and fix it with the Facade pattern: one OrderDesk class that does the steps in the right order, every time. Then how to keep a facade from becoming a class that does everything. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Shop`](before/Shop) | The program with the bug, as the video starts: every app calls every service |
| [`after/Shop`](after/Shop) | The fix: one front for placing an order |
| [`extended/Shop`](extended/Shop) | The fix, with the new request added: the fraud check request (one new service, one changed facade) |
| [`Facade.Tests`](Facade.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Shop
dotnet run
cd ../..

cd after/Shop
dotnet run
cd ../..

cd extended/Shop
dotnet run
cd ../..
```

## Test it

```
dotnet test Facade.Tests
```

## Try it yourself

1. Reproduce the bug: one app that charges before it reserves stock.
2. Add an OrderDesk facade with one PlaceOrder method, and make both apps use it.
3. Add a new step inside the facade, and see both apps get it.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Decorator](../../Structural/Decorator) · [Flyweight →](../../Structural/Flyweight)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
