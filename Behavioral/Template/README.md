# Template Method

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Strategy](../../Behavioral/Strategy) · [Visitor →](../../Behavioral/Visitor)</sub>

<a href="https://www.youtube.com/watch?v=beTv62Bh7T0&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/beTv62Bh7T0/maxresdefault.jpg" width="560" alt="Watch the lesson: Template Method in C# Explained: One Set of Steps, Many Importers"></a>

▶ **Watch the lesson:** [Template Method in C# Explained: One Set of Steps, Many Importers](https://www.youtube.com/watch?v=beTv62Bh7T0&list=PLOjjg95H4i1g)

The CSV import skips a record with a negative age; the JSON import saves it. We run real code with that bug (a simple CSV reader: one record per line, no quoted fields), see how two copies of the same steps drifted apart, and fix it with the Template Method pattern: the base class owns the steps and the check, and each importer only fills in how to read its format. Then we add an XML importer that gets the check for free. Three interview questions at the end, with time to think.

## The code

> [!TIP]
> Every file here is exactly the code shown in the video.

| Folder | What it is |
|---|---|
| [`before/Import`](before/Import) | The program with the bug, as the video starts: each importer has its own copy of the steps |
| [`after/Import`](after/Import) | The fix: the steps live in one place |
| [`extended/Import`](extended/Import) | The fix, with the new request added: the XML request (one new class, three new lines) |
| [`TemplateMethod.Tests`](TemplateMethod.Tests) | MSTest tests: the pattern's rules, and what each version prints |

## Run it

From this folder:

```
cd before/Import
dotnet run
cd ../..

cd after/Import
dotnet run
cd ../..

cd extended/Import
dotnet run
cd ../..
```

## Test it

```
dotnet test TemplateMethod.Tests
```

## Try it yourself

1. Reproduce the bug: two importers, one missing the age check.
2. Move the steps into an abstract DataImporter with an abstract Read and a Finished hook.
3. Add an XmlImporter, and watch it skip the bad record too.

> [!NOTE]
> **Setup:** a .NET 8 console project (C# 12), with implicit usings on. Build the before and after examples as separate projects. Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.

---

<sub>[↑ All 23 patterns](../../README.md#the-lessons) · [← Strategy](../../Behavioral/Strategy) · [Visitor →](../../Behavioral/Visitor)</sub>

<sub>More interview revision: ▶ [Git Tutorial, beginner to advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) · YouTube: [@Ajdcode](https://www.youtube.com/@Ajdcode)</sub>
