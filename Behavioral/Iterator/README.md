# Iterator

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Interpreter](../../Behavioral/Interpreter) · [Mediator →](../../Behavioral/Mediator)</sub>

<a href="https://www.youtube.com/watch?v=E6yj3bbfig8&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/E6yj3bbfig8/maxresdefault.jpg" width="560" alt="Watch the lesson: Iterator in C# Explained: IEnumerable, yield return, and a Playlist Bug"></a>

▶ **Watch the lesson:** [Iterator in C# Explained: IEnumerable, yield return, and a Playlist Bug](https://www.youtube.com/watch?v=E6yj3bbfig8&list=PLOjjg95H4i1g)

Viewing a playlist A to Z quietly changes the order it plays in. We run real code with that bug, see why handing out the List let a screen sort the playlist itself, and fix it with the Iterator pattern, which C# has built in: IEnumerable, GetEnumerator and yield return. Then lazy iteration, and what happens when you change a List while looping over it. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Playlist`](before/Playlist) | The program with the bug, as the video starts: the playlist hands out its list |
| [`after/Playlist`](after/Playlist) | The fix: the playlist can be walked through, not changed |
| [`Iterator.Tests`](Iterator.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Playlist
dotnet run
cd ../..

cd after/Playlist
dotnet run
cd ../..
```

## Test it

```
dotnet test Iterator.Tests
```

## Try it yourself

1. Reproduce the bug: a screen that sorts the playlist's own list.
2. Make the list private, implement `IEnumerable<string>` with yield return, and give the A to Z screen an `IEnumerable<string>` that it sorts with Order().
3. Add a Backwards() method with yield return.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Interpreter](../../Behavioral/Interpreter) · [Mediator →](../../Behavioral/Mediator)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
