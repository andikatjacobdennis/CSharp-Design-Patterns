<p align="center">
  <a href="https://www.youtube.com/playlist?list=PLOjjg95H4i1g"><img src="docs/banner.svg" width="100%" alt="Design Patterns in C#: All 23 classic design patterns, one short lesson each, made for revising before a technical interview."></a>
</p>

<p align="center">
  <a href="https://www.youtube.com/playlist?list=PLOjjg95H4i1g"><img alt="Watch the series on YouTube" src="https://img.shields.io/badge/Watch_the_series-YouTube-FF0000?style=for-the-badge&logo=youtube&logoColor=white"></a>
  <a href="#quick-start"><img alt=".NET 8" src="https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"></a>
  <a href="#quick-start"><img alt="Tested with MSTest" src="https://img.shields.io/badge/Tests-MSTest-1a7f37?style=for-the-badge"></a>
  <a href="LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/License-MIT-24292f?style=for-the-badge"></a>
</p>

<p align="center">
  <b>All 23 classic design patterns, one short lesson each, made for revising before a technical interview.<br>
  Every lesson starts with real code that has a real bug, and fixes it step by step.</b>
</p>

<p align="center">
  <a href="https://www.youtube.com/watch?v=6OoXf350MgQ&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/6OoXf350MgQ/maxresdefault.jpg" width="560" alt="Start here: Design Patterns in C#: What They Are, and How to Revise Them Before an Interview"></a><br>
  <sub>▶ <b>Start here:</b> <a href="https://www.youtube.com/watch?v=6OoXf350MgQ&list=PLOjjg95H4i1g">Design Patterns in C#: What They Are, and How to Revise Them Before an Interview</a> · <a href="https://www.youtube.com/playlist?list=PLOjjg95H4i1g">the whole playlist</a></sub>
</p>

> [!TIP]
> **Revising Git as well?** Watch the [Git Tutorial: Beginner to Advanced, with 100 interview questions](https://www.youtube.com/playlist?list=PLadDtB2JhASQ): every command on Windows Command Prompt, from your first commit to senior topics. The written tutorial and all the answers are in [Git-Tutorial-Interview-Questions](https://github.com/andikatjacobdennis/Git-Tutorial-Interview-Questions).

## The 23 patterns at a glance

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/patterns-at-a-glance-dark.svg">
  <img src="docs/patterns-at-a-glance-light.svg" width="100%" alt="Creational, how objects are created: Singleton: One shared instance, created once; Factory Method: Subclasses decide which object to create; Abstract Factory: Families of objects that belong together; Builder: Build a complex object step by step; Prototype: Make new objects by copying one. Structural, how objects fit together: Adapter: Make one interface fit another; Bridge: Split what from how, so both can change; Composite: Treat a group like a single item; Decorator: Add behaviour by wrapping an object; Facade: One simple door to a complex system; Flyweight: Share what is the same, save memory; Proxy: A stand-in that controls access. Behavioral, how objects talk and share work: Chain of Responsibility: Pass a request along until one handles it; Command: A request as an object: queue it, undo it; Interpreter: Evaluate sentences of a small language; Iterator: Loop over items, hide how they are stored; Mediator: Objects talk through one coordinator; Memento: Save and restore state, keeping it private; Observer: Notify every subscriber of a change; State: Behaviour changes with the object's state; Strategy: Swap one algorithm for another; Template Method: Fixed steps, some filled in by subclasses; Visitor: New operations, no change to the classes.">
</picture>

## The lessons

Click a pattern's name for its code and exercises, or a picture to watch its video.

### Creational (5)

| Pattern | The bug it fixes | Video |
| --- | --- | :---: |
| **[Singleton](Creational/Singleton)** | The user picks a light theme, the settings page agrees, but the header stays dark. | <a href="https://www.youtube.com/watch?v=BsbVcW7aFsM&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/BsbVcW7aFsM/mqdefault.jpg" width="160" alt="Watch: Singleton in C# Explained: One Settings Object, and Why Many Teams Avoid It"></a> |
| **[Factory Method](Creational/FactoryMethod)** | We ask for a Markdown report, and it's saved as sales.txt. | <a href="https://www.youtube.com/watch?v=TLmXzwZRsqE&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/TLmXzwZRsqE/mqdefault.jpg" width="160" alt="Watch: Factory Method in C# Explained: Report Exporters, Step by Step"></a> |
| **[Abstract Factory](Creational/AbstractFactory)** | A dark settings screen ends up with a white text box, though the code compiles. | <a href="https://www.youtube.com/watch?v=xBnOKKr4cvQ&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/xBnOKKr4cvQ/mqdefault.jpg" width="160" alt="Watch: Abstract Factory in C# Explained with Light and Dark Themes"></a> |
| **[Builder](Creational/Builder)** | Our newsletter went out marked urgent, with its HTML shown as plain text, and the code compiled without a warning. | <a href="https://www.youtube.com/watch?v=0JLPbQsuqLk&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/0JLPbQsuqLk/mqdefault.jpg" width="160" alt="Watch: Builder in C# Explained: Stop Swapping Constructor Arguments"></a> |
| **[Prototype](Creational/Prototype)** | We copy last week's meeting, add someone to the copy, and they show up in the original too. | <a href="https://www.youtube.com/watch?v=qk_vTJkXmfc&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/qk_vTJkXmfc/mqdefault.jpg" width="160" alt="Watch: Prototype in C# Explained: Shallow Copy vs Deep Copy, the Bug Interviewers Love"></a> |

### Structural (7)

| Pattern | The bug it fixes | Video |
| --- | --- | :---: |
| **[Adapter](Structural/Adapter)** | An order of £49.99 is charged as 49p. | <a href="https://www.youtube.com/watch?v=giufuzYdNO4&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/giufuzYdNO4/mqdefault.jpg" width="160" alt="Watch: Why Did This £49.99 Order Charge Only 49p? · C# Adapter Pattern"></a> |
| **[Bridge](Structural/Bridge)** | We send the same text as an alert and as a reminder; one is shortened to fit, the other isn't. | <a href="https://www.youtube.com/watch?v=zNMAfy5-hMA&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/zNMAfy5-hMA/mqdefault.jpg" width="160" alt="Watch: Bridge in C# Explained: Stop the Class Explosion"></a> |
| **[Composite](Structural/Composite)** | A cart with a bundle inside a bundle shows a total that's 70 too low. | <a href="https://www.youtube.com/watch?v=MdeWBjWQk5A&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/MdeWBjWQk5A/mqdefault.jpg" width="160" alt="Watch: Composite in C# Explained: Bundles Inside Bundles, One Simple Total"></a> |
| **[Decorator](Structural/Decorator)** | The product page may show a saved price; checkout must not. | <a href="https://www.youtube.com/watch?v=bjV5zLPAso4&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/bjV5zLPAso4/mqdefault.jpg" width="160" alt="Watch: Decorator in C# Explained: Add Caching and Logging Without Touching the Class"></a> |
| **[Facade](Structural/Facade)** | A customer orders a mug on our mobile app; we take their money, then find out it's out of stock. | <a href="https://www.youtube.com/watch?v=EbnvQcjtMvU&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/EbnvQcjtMvU/mqdefault.jpg" width="160" alt="Watch: Facade in C# Explained: One Simple Front for a Complicated Checkout"></a> |
| **[Flyweight](Structural/Flyweight)** | A map with 2,000 trees holds 2,000 texture buffers for just three pictures. | <a href="https://www.youtube.com/watch?v=v_lMzftp658&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/v_lMzftp658/mqdefault.jpg" width="160" alt="Watch: Flyweight in C# Explained: 2,000 Trees, 3 Textures"></a> |
| **[Proxy](Structural/Proxy)** | Opening an album of six photos loads all six full-size images, though the user looks at one. | <a href="https://www.youtube.com/watch?v=LPXPKDk7MRY&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/LPXPKDk7MRY/mqdefault.jpg" width="160" alt="Watch: Proxy in C# Explained: Load Photos Only When Someone Looks"></a> |

### Behavioral (11)

| Pattern | The bug it fixes | Video |
| --- | --- | :---: |
| **[Chain of Responsibility](Behavioral/Chain%20of%20Responsibility)** | Company rule: over 20,000 goes to the board, but a 50,000 expense was approved by the director. | <a href="https://www.youtube.com/watch?v=JaUIW4ffG7E&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/JaUIW4ffG7E/mqdefault.jpg" width="160" alt="Watch: Chain of Responsibility in C# Explained: Expense Approvals, Step by Step"></a> |
| **[Command](Behavioral/Command)** | We type two words and press undo twice; the second undo says there's nothing to undo. | <a href="https://www.youtube.com/watch?v=U5Sx0oHEjUI&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/U5Sx0oHEjUI/mqdefault.jpg" width="160" alt="Watch: Command in C# Explained: Build Undo That Actually Works"></a> |
| **[Interpreter](Behavioral/Interpreter)** | Our calculator says 2 + 3 * 4 is 20. | <a href="https://www.youtube.com/watch?v=Kvz63qKKv4E&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/Kvz63qKKv4E/mqdefault.jpg" width="160" alt="Watch: Interpreter in C# Explained: Build a Tiny Calculator Language"></a> |
| **[Iterator](Behavioral/Iterator)** | Viewing a playlist A to Z quietly changes the order it plays in. | <a href="https://www.youtube.com/watch?v=E6yj3bbfig8&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/E6yj3bbfig8/mqdefault.jpg" width="160" alt="Watch: Iterator in C# Explained: IEnumerable, yield return, and a Playlist Bug"></a> |
| **[Mediator](Behavioral/Mediator)** | A customer switches from delivery to pickup; the address box switches off, but they're still charged for delivery. | <a href="https://www.youtube.com/watch?v=A1IWvDNM5tg&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/A1IWvDNM5tg/mqdefault.jpg" width="160" alt="Watch: Mediator in C# Explained: Stop Form Controls Talking to Each Other"></a> |
| **[Memento](Behavioral/Memento)** | We restore a saved draft; the text goes back, but the cursor is left past the end, and the next key press would crash. | <a href="https://www.youtube.com/watch?v=dkRmEGpRnxQ&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/dkRmEGpRnxQ/mqdefault.jpg" width="160" alt="Watch: Memento in C# Explained: Save and Restore State Without Breaking Encapsulation"></a> |
| **[Observer](Behavioral/Observer)** | Every new reaction to an order shipping, an email, analytics, loyalty points, means editing the Order class again. | <a href="https://www.youtube.com/watch?v=NuA5nDVQUac&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/NuA5nDVQUac/mqdefault.jpg" width="160" alt="Watch: C# Events: Add a Subscriber Without Editing Order · Observer Pattern"></a> |
| **[State](Behavioral/State)** | A customer cancels an order that's already on the delivery van, and the system refunds them. | <a href="https://www.youtube.com/watch?v=fsIo678-unM&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/fsIo678-unM/mqdefault.jpg" width="160" alt="Watch: State in C# Explained: An Order Workflow Without the Switch Statements"></a> |
| **[Strategy](Behavioral/Strategy)** | A new overnight shipping option went live, and it was free, by accident. | <a href="https://www.youtube.com/watch?v=q2sfsntsJ2U&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/q2sfsntsJ2U/mqdefault.jpg" width="160" alt="Watch: Strategy in C# Explained: Swap the Rule, Not the Code"></a> |
| **[Template Method](Behavioral/Template)** | The CSV import skips a record with a negative age; the JSON import saves it. | <a href="https://www.youtube.com/watch?v=beTv62Bh7T0&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/beTv62Bh7T0/mqdefault.jpg" width="160" alt="Watch: Template Method in C# Explained: One Set of Steps, Many Importers"></a> |
| **[Visitor](Behavioral/Visitor)** | We start selling speakers; tax is right, but shipping comes out free. | <a href="https://www.youtube.com/watch?v=d9HMX5tBcxc&list=PLOjjg95H4i1g"><img src="https://img.youtube.com/vi/d9HMX5tBcxc/mqdefault.jpg" width="160" alt="Watch: Visitor in C# Explained: Let the Compiler Find the Case You Forgot"></a> |

## How every lesson works

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/lesson-path-dark.svg">
  <img src="docs/lesson-path-light.svg" width="100%" alt="1. A real bug. 2. The fix, step by step. 3. Output: before, after. 4. The UML. 5. The trade-off. 6. Where .NET uses it. 7. Interview questions.">
</picture>

A small real program with a real bug, the fix step by step, the console output before and after, the UML, the trade-off, where .NET already uses the pattern, and interview questions, with time to think. Some lessons add a new request that the pattern makes easy.

## What is in each folder

```text
Creational/Singleton/
├── README.md               the lesson: the bug, how to run it, and exercises
├── before/Settings/        the program with the bug, as the video starts
├── after/Settings/         the fix, using the pattern
├── extended/…              (in some lessons) the fix, with the video's new request added
└── Singleton.Tests/        unit tests for the pattern's rules, and output tests
```

> [!TIP]
> Every file in `before/`, `after/` and `extended/` is exactly the code shown in the video. The output tests run
> each version and check that it prints exactly what the video shows.

## Quick start

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download) or newer (the projects target .NET 8 and also run on newer versions).

```
git clone https://github.com/andikatjacobdennis/CSharp-Design-Patterns.git
cd CSharp-Design-Patterns
cd Creational/Singleton/before/Settings
dotnet run
```

Run every test, for every lesson:

```
dotnet test DesignPatterns.sln
```

> [!NOTE]
> Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal
> point. The tests always use one format, so they pass on any computer.

## More from Ajdcode

| Video series | Code |
| --- | --- |
| ▶ [SOLID Principles in C#: Interview Revision (all 5 principles)](https://www.youtube.com/playlist?list=PLZ1Ge2ttG5Uw) | [CSharp-SOLID-Principles](https://github.com/andikatjacobdennis/CSharp-SOLID-Principles) |
| ▶ [Git Tutorial: Beginner to Advanced (100 interview questions)](https://www.youtube.com/playlist?list=PLadDtB2JhASQ) | [Git-Tutorial-Interview-Questions](https://github.com/andikatjacobdennis/Git-Tutorial-Interview-Questions) |

<p align="center"><sub>YouTube: <a href="https://www.youtube.com/@Ajdcode">@Ajdcode</a> · <a href="LICENSE">MIT License</a></sub></p>