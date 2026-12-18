# Chain of Responsibility

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Proxy](../../Structural/Proxy) · [Command →](../../Behavioral/Command)</sub>

<a href="https://www.youtube.com/watch?v=JaUIW4ffG7E&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/JaUIW4ffG7E/maxresdefault.jpg" width="560" alt="Watch the lesson: Chain of Responsibility in C# Explained: Expense Approvals, Step by Step"></a>

▶ **Watch the lesson:** [Chain of Responsibility in C# Explained: Expense Approvals, Step by Step](https://www.youtube.com/watch?v=JaUIW4ffG7E&list=PLOjjg95H4i1g)

Company rule: over 20,000 goes to the board. A 50,000 expense was approved by the director instead. We run real code with that bug, see why the board's else-if could never run, and fix it with the Chain of Responsibility pattern: approvers in a line, each stating its own limit, passing what it can't approve to the next. Then what happens when nobody handles a request, and the middleware pipeline every .NET web app uses. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Expenses`](before/Expenses) | The program with the bug, as the video starts: one method with every rule |
| [`after/Expenses`](after/Expenses) | The fix: a chain of approvers |
| [`extended/Expenses`](extended/Expenses) | The fix, with the new request added: the Finance request (one new class, one more link) |
| [`ChainOfResponsibility.Tests`](ChainOfResponsibility.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Expenses
dotnet run
cd ../..

cd after/Expenses
dotnet run
cd ../..

cd extended/Expenses
dotnet run
cd ../..
```

## Test it

```
dotnet test ChainOfResponsibility.Tests
```

## Try it yourself

1. Reproduce the bug: an else-if that can never be reached.
2. Make an Approver base class with a link to the next one, and four approvers with their own limits.
3. Let Finance approve over 5,000 and up to 10,000: one class, and one more link before the director.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Proxy](../../Structural/Proxy) · [Command →](../../Behavioral/Command)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
