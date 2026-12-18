# Builder

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Abstract Factory](../../Creational/AbstractFactory) · [Prototype →](../../Creational/Prototype)</sub>

<a href="https://www.youtube.com/watch?v=0JLPbQsuqLk&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/0JLPbQsuqLk/maxresdefault.jpg" width="560" alt="Watch the lesson: Builder in C# Explained: Stop Swapping Constructor Arguments"></a>

▶ **Watch the lesson:** [Builder in C# Explained: Stop Swapping Constructor Arguments](https://www.youtube.com/watch?v=0JLPbQsuqLk&list=PLOjjg95H4i1g)

Our newsletter went out marked urgent, with its HTML shown as plain text, and the code compiled without a warning. We run real code with that bug, see how two swapped bools caused it, and fix it step by step with the Builder pattern: named steps, related values set together, and a Build method that refuses a broken email. Then when required properties are the simpler choice. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Mail`](before/Mail) | The program with the bug, as the video starts: a constructor with seven arguments |
| [`after/Mail`](after/Mail) | The fix: built step by step, checked before it exists |
| [`Builder.Tests`](Builder.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Mail
dotnet run
cd ../..

cd after/Mail
dotnet run
cd ../..
```

## Test it

```
dotnet test Builder.Tests
```

## Try it yourself

1. Reproduce the bug: swap two bool arguments in a long constructor call.
2. Give Email a private constructor and a nested Builder with one method for each part.
3. Make Build throw when the recipient is missing, and watch it stop a broken email.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Abstract Factory](../../Creational/AbstractFactory) · [Prototype →](../../Creational/Prototype)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
