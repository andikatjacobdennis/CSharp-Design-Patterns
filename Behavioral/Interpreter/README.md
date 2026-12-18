# Interpreter

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Command](../../Behavioral/Command) · [Iterator →](../../Behavioral/Iterator)</sub>

<a href="https://www.youtube.com/watch?v=Kvz63qKKv4E&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/Kvz63qKKv4E/maxresdefault.jpg" width="560" alt="Watch the lesson: Interpreter in C# Explained: Build a Tiny Calculator Language"></a>

▶ **Watch the lesson:** [Interpreter in C# Explained: Build a Tiny Calculator Language](https://www.youtube.com/watch?v=Kvz63qKKv4E&list=PLOjjg95H4i1g)

Our calculator says 2 + 3 * 4 is 20. We run real code with that bug, see why reading left to right can't handle precedence, and fix it with the Interpreter pattern: one class for each rule of the language, and each sentence as a tree that evaluates itself. Then we add subtraction with one class, and look at expression trees in .NET. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Calc`](before/Calc) | The program with the bug, as the video starts: read it left to right |
| [`after/Calc`](after/Calc) | The fix: one class for each rule of the language |
| [`extended/Calc`](extended/Calc) | The fix, with the new request added: the subtraction request (one new class, one parser change) |
| [`Interpreter.Tests`](Interpreter.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Calc
dotnet run
cd ../..

cd after/Calc
dotnet run
cd ../..

cd extended/Calc
dotnet run
cd ../..
```

## Test it

```
dotnet test Interpreter.Tests
```

## Try it yourself

1. Reproduce the bug: evaluate 2 + 3 * 4 from left to right.
2. Make Number, Add and Multiply expressions, and a small parser that builds the tree.
3. Add Subtract, and check 10 - 2 - 3.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Command](../../Behavioral/Command) · [Iterator →](../../Behavioral/Iterator)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
