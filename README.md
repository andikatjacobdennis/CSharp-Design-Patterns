# Design Patterns in C#

The code from the **Design Patterns in C#** video series: all 23 classic design patterns, one short lesson each,
made for revising before a technical interview.

▶ **Watch the series:** [the playlist](https://www.youtube.com/playlist?list=PLOjjg95H4i1g), starting with
[Design Patterns in C#: What They Are, and How to Revise Them Before an Interview](https://www.youtube.com/watch?v=6OoXf350MgQ).

Every lesson follows the same path: a small real program with a real bug, the fix step by step, the console output
before and after, the UML, the trade-off, where .NET already uses the pattern, and interview questions.

## What's in each folder

- `before/`: the program with the bug, as the video starts.
- `after/`: the fix, using the pattern.
- `extended/` (in some lessons): the fix with the video's new request added, to show what the pattern makes easy.
- `<Pattern>.Tests/`: MSTest tests. The unit tests check the pattern's rules; the output tests run each version and
  check it prints exactly what the video shows.

Every file in `before/`, `after/` and `extended/` is exactly the code shown in the video.

### Creational

| Pattern | The bug it fixes | Lesson |
|---|---|---|
| [Singleton](Creational/Singleton) | The user picks a light theme, the settings page agrees, but the header stays dark. | [Watch](https://www.youtube.com/watch?v=BsbVcW7aFsM) |
| [Factory Method](Creational/FactoryMethod) | We ask for a Markdown report, and it's saved as sales.txt. | [Watch](https://www.youtube.com/watch?v=TLmXzwZRsqE) |
| [Abstract Factory](Creational/AbstractFactory) | A dark settings screen ends up with a white text box, though the code compiles. | [Watch](https://www.youtube.com/watch?v=xBnOKKr4cvQ) |
| [Builder](Creational/Builder) | Our newsletter went out marked urgent, with its HTML shown as plain text, and the code compiled without a warning. | [Watch](https://www.youtube.com/watch?v=0JLPbQsuqLk) |
| [Prototype](Creational/Prototype) | We copy last week's meeting, add someone to the copy, and they show up in the original too. | [Watch](https://www.youtube.com/watch?v=qk_vTJkXmfc) |

### Structural

| Pattern | The bug it fixes | Lesson |
|---|---|---|
| [Adapter](Structural/Adapter) | An order of £49.99 is charged as 49p. | [Watch](https://www.youtube.com/watch?v=giufuzYdNO4) |
| [Bridge](Structural/Bridge) | We send the same text as an alert and as a reminder; one is shortened to fit, the other isn't. | [Watch](https://www.youtube.com/watch?v=zNMAfy5-hMA) |
| [Composite](Structural/Composite) | A cart with a bundle inside a bundle shows a total that's 70 too low. | [Watch](https://www.youtube.com/watch?v=MdeWBjWQk5A) |
| [Decorator](Structural/Decorator) | The product page may show a saved price; checkout must not. | [Watch](https://www.youtube.com/watch?v=bjV5zLPAso4) |
| [Facade](Structural/Facade) | A customer orders a mug on our mobile app; we take their money, then find out it's out of stock. | [Watch](https://www.youtube.com/watch?v=EbnvQcjtMvU) |
| [Flyweight](Structural/Flyweight) | A map with 2,000 trees holds 2,000 texture buffers for just three pictures. | [Watch](https://www.youtube.com/watch?v=v_lMzftp658) |
| [Proxy](Structural/Proxy) | Opening an album of six photos loads all six full-size images, though the user looks at one. | [Watch](https://www.youtube.com/watch?v=LPXPKDk7MRY) |

### Behavioral

| Pattern | The bug it fixes | Lesson |
|---|---|---|
| [Chain of Responsibility](Behavioral/Chain%20of%20Responsibility) | Company rule: over 20,000 goes to the board, but a 50,000 expense was approved by the director. | [Watch](https://www.youtube.com/watch?v=JaUIW4ffG7E) |
| [Command](Behavioral/Command) | We type two words and press undo twice; the second undo says there's nothing to undo. | [Watch](https://www.youtube.com/watch?v=U5Sx0oHEjUI) |
| [Interpreter](Behavioral/Interpreter) | Our calculator says 2 + 3 * 4 is 20. | [Watch](https://www.youtube.com/watch?v=Kvz63qKKv4E) |
| [Iterator](Behavioral/Iterator) | Viewing a playlist A to Z quietly changes the order it plays in. | [Watch](https://www.youtube.com/watch?v=E6yj3bbfig8) |
| [Mediator](Behavioral/Mediator) | A customer switches from delivery to pickup; the address box switches off, but they're still charged for delivery. | [Watch](https://www.youtube.com/watch?v=A1IWvDNM5tg) |
| [Memento](Behavioral/Memento) | We restore a saved draft; the text goes back, but the cursor is left past the end, and the next key press would crash. | [Watch](https://www.youtube.com/watch?v=dkRmEGpRnxQ) |
| [Observer](Behavioral/Observer) | Every new reaction to an order shipping, an email, analytics, loyalty points, means editing the Order class again. | [Watch](https://www.youtube.com/watch?v=NuA5nDVQUac) |
| [State](Behavioral/State) | A customer cancels an order that's already on the delivery van, and the system refunds them. | [Watch](https://www.youtube.com/watch?v=fsIo678-unM) |
| [Strategy](Behavioral/Strategy) | A new overnight shipping option went live, and it was free, by accident. | [Watch](https://www.youtube.com/watch?v=q2sfsntsJ2U) |
| [Template Method](Behavioral/Template) | The CSV import skips a record with a negative age; the JSON import saves it. | [Watch](https://www.youtube.com/watch?v=beTv62Bh7T0) |
| [Visitor](Behavioral/Visitor) | We start selling speakers; tax is right, but shipping comes out free. | [Watch](https://www.youtube.com/watch?v=d9HMX5tBcxc) |

## Run a lesson

You need the .NET 8 SDK or newer (the projects target .NET 8 and also run on newer versions).

```
cd Creational/Singleton/before/Settings
dotnet run
```

## Run the tests

```
dotnet test DesignPatterns.sln
```

Numbers print in your computer's own regional format, so you may see a comma where the video shows a decimal point.
The tests always use one format, so they pass on any computer.

## License

MIT; see [LICENSE](LICENSE).
