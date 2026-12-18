# Factory Method

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Singleton](../../Creational/Singleton) · [Abstract Factory →](../../Creational/AbstractFactory)</sub>

<a href="https://www.youtube.com/watch?v=TLmXzwZRsqE&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/TLmXzwZRsqE/maxresdefault.jpg" width="560" alt="Watch the lesson: Factory Method in C# Explained: Report Exporters, Step by Step"></a>

▶ **Watch the lesson:** [Factory Method in C# Explained: Report Exporters, Step by Step](https://www.youtube.com/watch?v=TLmXzwZRsqE&list=PLOjjg95H4i1g)

We ask for a Markdown report, and it's saved as sales.txt. We run real code with that bug, see how two switch statements drifted apart, and fix it one small step at a time with the Factory Method pattern. Then we add an HTML report without changing any existing format or exporter, and talk about when passing an object in is simpler. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Reports`](before/Reports) | The program with the bug, as the video starts: one exporter that knows every format |
| [`after/Reports`](after/Reports) | The fix: each exporter decides which format to create |
| [`extended/Reports`](extended/Reports) | The fix, with the new request added: the HTML request (one new file, one new line) |
| [`FactoryMethod.Tests`](FactoryMethod.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Reports
dotnet run
cd ../..

cd after/Reports
dotnet run
cd ../..

cd extended/Reports
dotnet run -- html
cd ../..
```

## Test it

```
dotnet test FactoryMethod.Tests
```

## Try it yourself

1. Reproduce the bug: a new format added to one switch but not the other.
2. Give each format its own class, and an abstract CreateFormat method to the exporter.
3. Add HTML: one format and one exporter, plus one case in Program.cs.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Singleton](../../Creational/Singleton) · [Abstract Factory →](../../Creational/AbstractFactory)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
