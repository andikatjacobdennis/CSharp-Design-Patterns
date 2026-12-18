# Observer

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Memento](../../Behavioral/Memento) · [State →](../../Behavioral/State)</sub>

<a href="https://www.youtube.com/watch?v=NuA5nDVQUac&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/NuA5nDVQUac/maxresdefault.jpg" width="560" alt="Watch the lesson: C# Events: Add a Subscriber Without Editing Order · Observer Pattern"></a>

▶ **Watch the lesson:** [C# Events: Add a Subscriber Without Editing Order · Observer Pattern](https://www.youtube.com/watch?v=NuA5nDVQUac&list=PLOjjg95H4i1g)

Every new reaction to an order shipping, an email, analytics, loyalty points, means editing the Order class again. We run real code, see why the order knowing every service is the problem, and fix it with the Observer pattern, using C# events: the order announces it shipped, and services subscribe themselves. Then the memory leak from forgotten subscriptions, and observer versus publish-subscribe. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Orders`](before/Orders) | The program with the bug, as the video starts: the order calls everyone |
| [`after/Orders`](after/Orders) | The fix: the order announces it; whoever cares, listens |
| [`extended/Orders`](extended/Orders) | The fix, with the new request added: finance's request (one new class, one new line) |
| [`Observer.Tests`](Observer.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Orders
dotnet run
cd ../..

cd after/Orders
dotnet run
cd ../..

cd extended/Orders
dotnet run
cd ../..
```

## Test it

```
dotnet test Observer.Tests
```

## Try it yourself

1. Start with an Order that calls the email and analytics services directly.
2. Give Order a Shipped event, and make each service subscribe with +=.
3. Add a loyalty service without changing Order, then unsubscribe one with -=.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Memento](../../Behavioral/Memento) · [State →](../../Behavioral/State)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
