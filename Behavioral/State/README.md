# State

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Observer](../../Behavioral/Observer) · [Strategy →](../../Behavioral/Strategy)</sub>

<a href="https://www.youtube.com/watch?v=fsIo678-unM&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/fsIo678-unM/maxresdefault.jpg" width="560" alt="Watch the lesson: State in C# Explained: An Order Workflow Without the Switch Statements"></a>

▶ **Watch the lesson:** [State in C# Explained: An Order Workflow Without the Switch Statements](https://www.youtube.com/watch?v=fsIo678-unM&list=PLOjjg95H4i1g)

A customer cancels an order that's already on the delivery van, and the system refunds them. We run real code with that bug, see how a default branch quietly allowed it, and fix it with the State pattern: one class for each status, refusing every action by default and allowing only what makes sense. Then we add delivery, and compare state with strategy. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/OrderFlow`](before/OrderFlow) | The program with the bug, as the video starts: every action checks the status |
| [`after/OrderFlow`](after/OrderFlow) | The fix: one class for each state |
| [`State.Tests`](State.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/OrderFlow
dotnet run
cd ../..

cd after/OrderFlow
dotnet run
cd ../..
```

## Test it

```
dotnet test State.Tests
```

## Try it yourself

1. Reproduce the bug: a Cancel switch whose default branch allows cancelling a shipped order.
2. Make an OrderState base class that refuses everything, and one class per state.
3. Add Delivered, allowed only from Shipped.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Observer](../../Behavioral/Observer) · [Strategy →](../../Behavioral/Strategy)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
