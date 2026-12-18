# Command

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Chain of Responsibility](../../Behavioral/Chain%20of%20Responsibility) · [Interpreter →](../../Behavioral/Interpreter)</sub>

<a href="https://www.youtube.com/watch?v=U5Sx0oHEjUI&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/U5Sx0oHEjUI/maxresdefault.jpg" width="560" alt="Watch the lesson: Command in C# Explained: Build Undo That Actually Works"></a>

▶ **Watch the lesson:** [Command in C# Explained: Build Undo That Actually Works](https://www.youtube.com/watch?v=U5Sx0oHEjUI&list=PLOjjg95H4i1g)

We type two words and press undo twice; the second undo says there's nothing to undo. We run real code with that bug, see why remembering one last action isn't enough, and fix it with the Command pattern: every action is an object that knows how to undo itself, kept in a history stack. Then redo, macros, queues, and the ICommand interface in .NET user interfaces. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Editor`](before/Editor) | The program with the bug, as the video starts: the editor remembers one thing |
| [`after/Editor`](after/Editor) | The fix: every action is a command object |
| [`Command.Tests`](Command.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Editor
dotnet run
cd ../..

cd after/Editor
dotnet run
cd ../..
```

## Test it

```
dotnet test Command.Tests
```

## Try it yourself

1. Reproduce the bug: an editor that only remembers its last action.
2. Make TypeCommand and DeleteCommand, each with Execute and Undo, and a History stack.
3. Add redo with a second stack.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Chain of Responsibility](../../Behavioral/Chain%20of%20Responsibility) · [Interpreter →](../../Behavioral/Interpreter)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
