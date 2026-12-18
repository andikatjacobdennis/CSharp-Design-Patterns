# Prototype

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Builder](../../Creational/Builder) · [Adapter →](../../Structural/Adapter)</sub>

<a href="https://www.youtube.com/watch?v=qk_vTJkXmfc&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/qk_vTJkXmfc/maxresdefault.jpg" width="560" alt="Watch the lesson: Prototype in C# Explained: Shallow Copy vs Deep Copy, the Bug Interviewers Love"></a>

▶ **Watch the lesson:** [Prototype in C# Explained: Shallow Copy vs Deep Copy, the Bug Interviewers Love](https://www.youtube.com/watch?v=qk_vTJkXmfc&list=PLOjjg95H4i1g)

We copy last week's meeting, add someone to the copy, and they show up in the original too. We run real code with that bug, see exactly why a shallow copy caused it, and fix it with the Prototype pattern: the object copies itself, copying what can change and sharing what can't. Then templates, and the .NET facts interviewers ask about: ICloneable, Array.Clone and records' with expressions. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Meetings`](before/Meetings) | The program with the bug, as the video starts: a quick copy |
| [`after/Meetings`](after/Meetings) | The fix: the meeting knows how to copy itself |
| [`extended/Meetings`](extended/Meetings) | The fix, with the new request added: the templates request (Program.cs only) |
| [`Prototype.Tests`](Prototype.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Meetings
dotnet run
cd ../..

cd after/Meetings
dotnet run
cd ../..

cd extended/Meetings
dotnet run
cd ../..
```

## Test it

```
dotnet test Prototype.Tests
```

## Try it yourself

1. Reproduce the bug: copy a meeting with MemberwiseClone and add an attendee to the copy.
2. Add a Clone method that gives the copy its own list and shares the immutable room.
3. Keep templates in a dictionary and clone them.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Builder](../../Creational/Builder) · [Adapter →](../../Structural/Adapter)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
