# Singleton

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [Factory Method →](../../Creational/FactoryMethod)</sub>

<a href="https://www.youtube.com/watch?v=BsbVcW7aFsM&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/BsbVcW7aFsM/maxresdefault.jpg" width="560" alt="Watch the lesson: Singleton in C# Explained: One Settings Object, and Why Many Teams Avoid It"></a>

▶ **Watch the lesson:** [Singleton in C# Explained: One Settings Object, and Why Many Teams Avoid It](https://www.youtube.com/watch?v=BsbVcW7aFsM&list=PLOjjg95H4i1g)

The user picks a light theme, the settings page agrees, but the header stays dark. We run real code with that bug, see why two copies of the settings caused it, and fix it with the Singleton pattern: a private constructor, and one instance created safely, once, with `Lazy<T>`. Then the honest part: why many teams avoid singletons, and the one-instance alternative they use instead. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Settings`](before/Settings) | The program with the bug, as the video starts: every screen makes its own settings |
| [`after/Settings`](after/Settings) | The fix: one shared instance |
| [`Singleton.Tests`](Singleton.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Settings
dotnet run
cd ../..

cd after/Settings
dotnet run
cd ../..
```

## Test it

```
dotnet test Singleton.Tests
```

## Try it yourself

1. Reproduce the bug: two screens that each create their own settings with new.
2. Make the constructor private and add a static Instance property backed by `Lazy<T>`.
3. Try to write new AppSettings() in another class, and read the build error.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [Factory Method →](../../Creational/FactoryMethod)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
