# Memento

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Mediator](../../Behavioral/Mediator) · [Observer →](../../Behavioral/Observer)</sub>

<a href="https://www.youtube.com/watch?v=dkRmEGpRnxQ&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/dkRmEGpRnxQ/maxresdefault.jpg" width="560" alt="Watch the lesson: Memento in C# Explained: Save and Restore State Without Breaking Encapsulation"></a>

▶ **Watch the lesson:** [Memento in C# Explained: Save and Restore State Without Breaking Encapsulation](https://www.youtube.com/watch?v=dkRmEGpRnxQ&list=PLOjjg95H4i1g)

We restore a saved draft; the text goes back, but the cursor is left past the end, and the next key press would crash. We run real code with that bug, see why saving only some public fields caused it, and fix it with the Memento pattern: the editor packs its whole state into a snapshot that only it can open, and a history keeps the snapshots. Then memento versus command for undo. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Drafts`](before/Drafts) | The program with the bug, as the video starts: the editor's state is public |
| [`after/Drafts`](after/Drafts) | The fix: the editor saves and restores itself |
| [`extended/Drafts`](extended/Drafts) | The fix, with the new request added: the selection request (only the editor changes) |
| [`Memento.Tests`](Memento.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Drafts
dotnet run
cd ../..

cd after/Drafts
dotnet run
cd ../..

cd extended/Drafts
dotnet run
cd ../..
```

## Test it

```
dotnet test Memento.Tests
```

## Try it yourself

1. Reproduce the bug: save and restore only the text of an editor with a cursor.
2. Make the state private, and add Save and Restore with a private State record.
3. Keep snapshots in a History stack, and restore the last one.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Mediator](../../Behavioral/Mediator) · [Observer →](../../Behavioral/Observer)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
