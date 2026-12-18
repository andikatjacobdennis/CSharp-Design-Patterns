# Adapter

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Prototype](../../Creational/Prototype) · [Bridge →](../../Structural/Bridge)</sub>

<a href="https://www.youtube.com/watch?v=giufuzYdNO4&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/giufuzYdNO4/maxresdefault.jpg" width="560" alt="Watch the lesson: Why Did This £49.99 Order Charge Only 49p? · C# Adapter Pattern"></a>

▶ **Watch the lesson:** [Why Did This £49.99 Order Charge Only 49p? · C# Adapter Pattern](https://www.youtube.com/watch?v=giufuzYdNO4&list=PLOjjg95H4i1g)

An order of £49.99 is charged as 49p. We run real code with that bug, see how calling a payment partner's client directly caused it, and fix it with the Adapter pattern: one small class that converts our decimal amounts to their pence, once. Then a fake gateway for tests, and the honest limits of adapters. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Payments`](before/Payments) | The program with the bug, as the video starts: checkout calls the partner's client directly |
| [`after/Payments`](after/Payments) | The fix: an adapter makes the partner fit our interface |
| [`extended/Payments`](extended/Payments) | The fix, with the new request added: a fake gateway for tests (one new file, two new lines) |
| [`Adapter.Tests`](Adapter.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Payments
dotnet run
cd ../..

cd after/Payments
dotnet run
cd ../..

cd extended/Payments
dotnet run
cd ../..
```

## Test it

```
dotnet test Adapter.Tests
```

## Try it yourself

1. Reproduce the bug: cast a decimal total straight to int pence.
2. Define IPaymentGateway, and write an adapter that converts and calls the partner.
3. Give Checkout a FakeGateway and run it with no real payments.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Prototype](../../Creational/Prototype) · [Bridge →](../../Structural/Bridge)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
