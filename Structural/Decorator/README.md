# Decorator

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Composite](../../Structural/Composite) · [Facade →](../../Structural/Facade)</sub>

<a href="https://www.youtube.com/watch?v=bjV5zLPAso4&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/bjV5zLPAso4/maxresdefault.jpg" width="560" alt="Watch the lesson: Decorator in C# Explained: Add Caching and Logging Without Touching the Class"></a>

▶ **Watch the lesson:** [Decorator in C# Explained: Add Caching and Logging Without Touching the Class](https://www.youtube.com/watch?v=bjV5zLPAso4&list=PLOjjg95H4i1g)

The product page may show a saved price; checkout must not. It did. We run real code with that bug, see how caching built into the service (with a flag nobody remembered) caused it, and fix it with the Decorator pattern: the core does one job, and caching and logging are wrappers each caller chooses. Then why the order of wrappers matters, and the decorators already in .NET. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Prices`](before/Prices) | The program with the bug, as the video starts: caching built into the service |
| [`after/Prices`](after/Prices) | The fix: each extra is a wrapper |
| [`Decorator.Tests`](Decorator.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Prices
dotnet run
cd ../..

cd after/Prices
dotnet run
cd ../..
```

## Test it

```
dotnet test Decorator.Tests
```

## Try it yourself

1. Reproduce the bug: a cache built into the service, on by default.
2. Split it: a core SupplierPrices, plus CachedPrices and LoggedPrices that wrap any IPriceService.
3. Wrap them in both orders, and compare the log.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Composite](../../Structural/Composite) · [Facade →](../../Structural/Facade)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
