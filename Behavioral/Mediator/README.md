# Mediator

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Iterator](../../Behavioral/Iterator) · [Memento →](../../Behavioral/Memento)</sub>

<a href="https://www.youtube.com/watch?v=A1IWvDNM5tg&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/A1IWvDNM5tg/maxresdefault.jpg" width="560" alt="Watch the lesson: Mediator in C# Explained: Stop Form Controls Talking to Each Other"></a>

▶ **Watch the lesson:** [Mediator in C# Explained: Stop Form Controls Talking to Each Other](https://www.youtube.com/watch?v=A1IWvDNM5tg&list=PLOjjg95H4i1g)

A customer switches from delivery to pickup; the address box switches off, but they're still charged for delivery. We run real code with that bug, see why controls that update each other directly missed it, and fix it with the Mediator pattern: each control reports to the checkout form, and the form works everything out in one place. Then we add gift wrap with one small control and one rule. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Checkout`](before/Checkout) | The program with the bug, as the video starts: the controls update each other |
| [`after/Checkout`](after/Checkout) | The fix: one form coordinates the controls |
| [`Mediator.Tests`](Mediator.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Checkout
dotnet run
cd ../..

cd after/Checkout
dotnet run
cd ../..
```

## Test it

```
dotnet test Mediator.Tests
```

## Try it yourself

1. Reproduce the bug: a pickup option that can't reach the price label.
2. Make every control notify a CheckoutForm mediator, which updates the others.
3. Add a gift wrap box, with one rule in the mediator.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Iterator](../../Behavioral/Iterator) · [Memento →](../../Behavioral/Memento)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
