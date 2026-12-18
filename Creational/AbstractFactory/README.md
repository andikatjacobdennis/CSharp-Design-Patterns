# Abstract Factory

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Factory Method](../../Creational/FactoryMethod) · [Builder →](../../Creational/Builder)</sub>

<a href="https://www.youtube.com/watch?v=xBnOKKr4cvQ&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/xBnOKKr4cvQ/maxresdefault.jpg" width="560" alt="Watch the lesson: Abstract Factory in C# Explained with Light and Dark Themes"></a>

▶ **Watch the lesson:** [Abstract Factory in C# Explained with Light and Dark Themes](https://www.youtube.com/watch?v=xBnOKKr4cvQ&list=PLOjjg95H4i1g)

Why does a dark settings screen end up with a white text box, even though the code compiles? We run real code with that bug, find out why it happens, fix it one small step at a time with the Abstract Factory pattern, and look at the trade-off it brings. Then three interview questions, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Themes`](before/Themes) | The program with the bug, as the video starts: each screen picks its own controls |
| [`after/Themes`](after/Themes) | The fix: one factory for each theme |
| [`extended/Themes`](extended/Themes) | The fix, with the new request added: the high contrast request (one new file, one changed selector) |
| [`AbstractFactory.Tests`](AbstractFactory.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Themes
dotnet run
cd ../..

cd after/Themes
dotnet run
cd ../..

cd extended/Themes
dotnet run -- HighContrast
cd ../..
```

## Test it

```
dotnet test AbstractFactory.Tests
```

## Try it yourself

1. Reproduce the mismatch: a screen that creates its own controls with new.
2. Switch to the factory: every screen asks one IThemeFactory for both controls.
3. Add High Contrast: one new factory and its controls, plus one line in the selector.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Factory Method](../../Creational/FactoryMethod) · [Builder →](../../Creational/Builder)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
