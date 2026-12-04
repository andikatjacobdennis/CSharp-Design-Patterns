# Bridge

▶ **Watch the lesson:** [Bridge in C# Explained: Stop the Class Explosion](https://www.youtube.com/watch?v=zNMAfy5-hMA)

We send the same text as an alert and as a reminder; one is shortened to fit, the other isn't. We run real code with that bug, see how one class for every message and channel caused it, and fix it with the Bridge pattern: message kinds on one side, channels on the other, joined by a reference. Then we add push notifications with one class. Three interview questions at the end, with time to think.

## The code

Every file here is exactly the code shown in the video.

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

Setup: a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.
