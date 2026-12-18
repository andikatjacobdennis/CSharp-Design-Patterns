# Bridge

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Adapter](../../Structural/Adapter) · [Composite →](../../Structural/Composite)</sub>

<a href="https://www.youtube.com/watch?v=zNMAfy5-hMA&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/zNMAfy5-hMA/maxresdefault.jpg" width="560" alt="Watch the lesson: Bridge in C# Explained: Stop the Class Explosion"></a>

▶ **Watch the lesson:** [Bridge in C# Explained: Stop the Class Explosion](https://www.youtube.com/watch?v=zNMAfy5-hMA&list=PLOjjg95H4i1g)

We send the same text as an alert and as a reminder; one is shortened to fit, the other isn't. We run real code with that bug, see how one class for every message and channel caused it, and fix it with the Bridge pattern: message kinds on one side, channels on the other, joined by a reference. Then we add push notifications with one class. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Notify`](before/Notify) | The program with the bug, as the video starts: one class for every message and channel |
| [`after/Notify`](after/Notify) | The fix: message kinds on one side, channels on the other |
| [`extended/Notify`](extended/Notify) | The fix, with the new request added: the push request (one new class, one new line) |
| [`Bridge.Tests`](Bridge.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Notify
dotnet run
cd ../..

cd after/Notify
dotnet run
cd ../..

cd extended/Notify
dotnet run
cd ../..
```

## Test it

```
dotnet test Bridge.Tests
```

## Try it yourself

1. Reproduce the bug: four combination classes, one missing the length rule.
2. Split them: an IChannel side, and a Notification side that holds a channel.
3. Add PushChannel, and send any kind of message with it.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Adapter](../../Structural/Adapter) · [Composite →](../../Structural/Composite)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
