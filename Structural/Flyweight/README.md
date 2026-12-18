# Flyweight

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Facade](../../Structural/Facade) · [Proxy →](../../Structural/Proxy)</sub>

<a href="https://www.youtube.com/watch?v=v_lMzftp658&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/v_lMzftp658/maxresdefault.jpg" width="560" alt="Watch the lesson: Flyweight in C# Explained: 2,000 Trees, 3 Textures"></a>

▶ **Watch the lesson:** [Flyweight in C# Explained: 2,000 Trees, 3 Textures](https://www.youtube.com/watch?v=v_lMzftp658&list=PLOjjg95H4i1g)

A map with 2,000 trees holds 2,000 texture buffers for just three pictures. We run real code, count the buffers and read the managed heap, then fix it with the Flyweight pattern: shared, read-only tree types handed out by a small factory, and trees that keep only their position. Intrinsic and extrinsic state explained, and why string interning in .NET works the same way. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Forest`](before/Forest) | The program with the bug, as the video starts: every tree has its own copy |
| [`after/Forest`](after/Forest) | The fix: trees share one texture per kind |
| [`Flyweight.Tests`](Flyweight.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Forest
dotnet run
cd ../..

cd after/Forest
dotnet run
cd ../..
```

## Test it

```
dotnet test Flyweight.Tests
```

## Try it yourself

1. Plant 2,000 trees that each load their own texture, and count the texture buffers.
2. Move the texture into a shared, read-only TreeType, handed out by a factory.
3. Count again (three buffers), then try a million trees.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Facade](../../Structural/Facade) · [Proxy →](../../Structural/Proxy)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
