# Proxy

▶ **Watch the lesson:** [Proxy in C# Explained: Load Photos Only When Someone Looks](https://www.youtube.com/watch?v=LPXPKDk7MRY)

Opening an album of six photos loads all six full-size images, though the user looks at one. We run a small demo where each log line stands in for one photo load, and watch it happen, then fix it with the Proxy pattern: a stand-in with the same interface that loads the real photo only when it's shown. Then protection and remote proxies, `Lazy<T>` and DispatchProxy in .NET, and how a proxy differs from a decorator. Three interview questions at the end, with time to think.

## The code

Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Gallery`](before/Gallery) | The program with the bug, as the video starts: every photo loads straight away |
| [`after/Gallery`](after/Gallery) | The fix: a stand-in loads the photo on first use |
| [`Proxy.Tests`](Proxy.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Gallery
dotnet run
cd ../..

cd after/Gallery
dotnet run
cd ../..
```

## Test it

```
dotnet test Proxy.Tests
```

## Try it yourself

1. Create six photos that load in their constructors, and watch the album wait.
2. Add an IPhoto interface and a LazyPhoto proxy that creates the photo on first Show.
3. Show the same photo twice, and check it's loaded only once.

Setup: a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.
