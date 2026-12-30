# CS2X language: differences from C#

CS2X compiles a subset of C#. This file lists the places where a CS2X program differs from the same program compiled by the C# compiler and run on .NET, and nothing else: what is not listed here is as in C#. A difference is one of two kinds:

- **Refused.** C# accepts the code and CS2X does not build it. The entry names the error.
- **Different.** CS2X builds the code and the program does something else than on .NET.

The command line, the targets, the platforms and the core library (collections, vectors, threads) are in `DOCS.md`. This file is changed together with the language: a rule that is added, changed or removed is added, changed or removed here, and `DocsTests` fails when an error of an analyzer or of the compiler is not named in this file.

The targets are C, JavaScript (JS), Java, Python, BrightScript, HLSL, GLSL and Metal. An entry holds for every target unless it names one. A shader, of HLSL, of GLSL or of the Metal Shading Language, is a much smaller language; "HLSL shaders" lists what holds for it alone, "GLSL shaders" what differs for GLSL, and "Metal shaders" what differs for Metal.

Error numbers:

| Number | Whose error it is |
|---|---|
| `CSxxxx` | The C# compiler. |
| `CS2X1xxx` | An analyzer of CS2X. It is reported for all code of the project, and also shown in the IDE. |
| `CS2X2xxx` | The CS2X compiler, when it reads the program: `CS2X2001` for what is not supported, `CS2X2002` for an interface that is used in a way a type class cannot be. It is reported only for code that `Main` can reach. |
| `CS2X3xxx` to `CS2X9xxx` | One target, when it writes the program: `CS2X4001` is the JavaScript target, `CS2X8xxx` the HLSL target, `CS2X90xx` the GLSL target and `CS2X95xx` the Metal target. |

## The program

**The whole program is source.** Every method the program calls has its C# source in the project, in a project it references, or in the core library. A reference to a compiled assembly or a package is not used. A method without a body is refused (`CS2X2001`).

**The library is the CS2X core library of the target, not the .NET library.** A type or member the core library does not have is an error of the C# compiler (`CS0518`, `CS0117`, `CS1061`).

**C# features the core library does not carry are C# errors.** Each of these is refused by the C# compiler because a type it needs is missing: `decimal`, records, `init` and `required` members, default interface methods, static abstract interface members, `Span<T>`, UTF-8 string literals (`"x"u8`), collection initializers (`new List<int> { 1, 2 }`, `new Dictionary<string, int> { { "a", 1 } }`), `object.GetType()`. An index initializer (`new Dictionary<string, int> { ["a"] = 1 }`) is accepted.

**`Main` is `static void Main()` or `static int Main()`, each with or without a `string[] args` parameter.** There is no `async` `Main`, and top-level statements are refused (`CS2X1023`).

**Only code that `Main` can reach is compiled.** An error of the CS2X compiler (`CS2X2xxx`) is reported only for code that can be reached. An error of an analyzer (`CS2X1xxx`) is reported for all code.

**An exception nothing catches ends the program with exit code 1.** It writes `Unhandled exception. System.InvalidOperationException: the message` to standard error, without a stack trace. .NET writes the stack trace as well and ends with another exit code (134 on Linux).

## C# features that are refused

Each row is refused on every target.

| Feature | Error |
|---|---|
| `async` and `await`, also `await using` and `await foreach` | `CS2X1001` |
| LINQ query expressions (`from x in y select x`) | `CS2X1002`; C# reports `CS1935` first |
| Lambdas and anonymous methods. A local function is the way to write one, and it captures the variables around it as a lambda does ("Delegates and local functions"). | `CS2X1003` |
| Pattern matching: `is null`, `is not`, `is T x`, `switch` expressions, a `case` with a pattern or `when`. `x is T` with a class type stays. | `CS2X1004` |
| Records, `with` and `init` | `CS2X1005`; C# reports `CS0518` first |
| Iterators (`yield return`, `yield break`) | `CS2X1006` |
| `dynamic` | `CS2X1007` |
| Nullable reference types: `string?`, `#nullable enable`, the `!` operator, and `<Nullable>enable</Nullable>` in the project file. Every reference can be null. | `CS2X1009` |
| Unsafe code: pointers, `stackalloc`, `fixed`, `unsafe` blocks, and `sizeof` of a type that is not a primitive: of a struct or a pointer, and of an enum, which C# has as a constant. `sizeof` of a primitive type stays: `sizeof(int)` is the constant 4 on every target, also where the target keeps an `int` in something else. | `CS2X1011` |
| Events | `CS2X1012` |
| Exception filters (`catch (E e) when (...)`) | `CS2X1014` |
| `checked`. `unchecked` is accepted and changes nothing ("Numbers on each target"). | `CS2X1015` |
| Arrays of more than one dimension (`int[,]`). An array of arrays (`int[][]`) stays. | `CS2X1016` |
| `ref` returns, giving a `ref` local other storage (`p = ref other;`), `ref` foreach variables and `ref struct`. `ref`, `out` and `in` parameters stay, and so do `ref` locals and `ref readonly` locals (`ref var p = ref items[i];`), which name a variable, a field or an array element and do what they do in .NET on every target. | `CS2X1017` |
| Anonymous types (`new { A = 1 }`) | `CS2X1018` |
| Index from the end (`^1`) and ranges (`a..b`) | `CS2X1019`; C# reports `CS0518` first |
| `typeof` | `CS2X1021` |
| Finalizers (`~Type()`) | `CS2X1022` |
| Alignment and format in an interpolated string (`{x,5}`, `{x:F2}`) | `CS2X1024` |
| Collection expressions (`int[] a = [1, 2, 3];`) | `CS2X1025` |
| Primary constructors of a class or struct | `CS2X1027` |
| The operator `>>>` | `CS2X2001` |
| Array covariance (`object[] a = new string[1];`) | `CS2X2001` |
| An argument that is no constant for a parameter with `[ConstantExpected]` of an `extern` method (the immediate operand of an intrinsic: `Sse2.Shuffle(value, control)`) | `CS2X2001` |

## Interfaces

An interface is a type class: it says what a type can do, and it is never the type of a value. A method with an interface parameter is compiled once for each type that is passed to it, as a generic method is.

**An interface is the type of a method parameter or a generic constraint, and of nothing else.** It is not the type of a field, a local, a property, a return value, an array element or a type argument (`List<IShape>`, `Func<IShape, int>`, `IEnumerable<int>` as a return type). `CS2X1030`.

**Nothing is cast to an interface or tested for one.** `(IShape)x`, `x is IShape` and `x as IShape` are refused. `CS2X1031`.

**A virtual or abstract method, a delegate and a virtual indexer have no interface parameter.** `CS2X1032`; `CS2X2002` where the compiler finds it.

**An interface declares instance methods, properties and indexers without a body, and nothing else.** A constant, a static member, a nested type or a member with a body is refused. `CS2X1026`. A type implements a property of an interface with a field or with accessor bodies ("Properties and indexers").

**The argument for an interface parameter has a class or struct type the compiler knows.** `null` cannot be passed. `CS2X2002`.

**The type the argument is declared with decides which implementation is called.** The call is bound when the program is built, to the type the argument has in the source. A class that implements the interface again, with a method that hides the one of its base class, is not seen through a variable of the base class. A `virtual` implementation that a subclass overrides is still called as in C#.

```csharp
public class Animal : ISound { public string Sound() { return "animal"; } }
public class Dog : Animal, ISound { public new string Sound() { return "dog"; } }

static string Hear(ISound s) { return s.Sound(); }

Animal a = new Dog();
Hear(a);            // .NET: dog      CS2X: animal
Hear(new Dog());    // dog on both
```

## A value type is not an object

A value type (a primitive, an enum, a struct, a tuple, a nullable value) is not an object in CS2X, and nothing is boxed. What .NET does by boxing is an error when the program is built:

```csharp
object held = 5;                  // CS2X1033: a value type is not an object
Console.WriteLine(point);         // CS2X1033: write Console.WriteLine(point.ToString())
string.Format("{0}", 5);          // CS2X1033: write 5.ToString()
int back = (int)held;             // CS2X1034: an object never holds a value type
bool same = point.Equals(held);   // CS2X1035: a value type has no Equals(object)
string name = day.ToString();     // CS2X1036: an enum has no ToString()
int hash = plain.GetHashCode();   // CS2X1036: a struct that declares no GetHashCode() has none
```

- **What a value type has.** The methods it declares, `==`, and typed equality (`Equals(T)`). `ToString()` and `GetHashCode()` are called on the value itself. A struct that declares no `ToString()` gives the name of its type, as in .NET. `Equals(object)` may be declared in a struct where C# asks for it; it is not part of the program that is built.
- **`value is object`.** Answered when the program is built: true for a value, and whether there is a value for a nullable one. A test of an object for a value type (`held is int`) is CS2X1034.
- **Generic code.** `EqualityComparer<T>.Default.Equals(a, b)` and `.GetHashCode(a)` compare and hash values of a type parameter. They are written out for each type argument: `==` for a primitive or an enum, `Equals(T)` for a struct, the text for strings, `object.Equals` for a class. For `double` and `float` that is `==`, so `NaN` is not equal to `NaN`, where .NET says it is.
- **A value in an object.** A program that needs one puts the value into an instance of a class it declares.

What is refused, in full:

- **A value is not converted to `object`, `ValueType`, `Enum` or an interface.** That includes an argument for an `object` or `params object[]` parameter, an element of an `object[]`, and `foreach (object x in numbers)`. `CS2X1033`. A value in a string concatenation or an interpolated string is not boxing and stays. A struct that is passed for an interface parameter is not converted either: the method is compiled for the struct ("Interfaces").
- **An object is not converted to a value type or tested for one.** `(int)held`, `held is int`, `held as int?`. `CS2X1034`.
- **A value has no `Equals(object)`.** `CS2X1035`.
- **A value type has only the methods it declares.** An enum has no `ToString()`, also not in a concatenation (`"day " + day`), and a struct that declares no `GetHashCode()` has none. `CS2X1036`.

## A nullable value type

A nullable value type (`int?`, `Nullable<T>`) is a struct of a flag and a value, as in .NET: `null` is the struct with the flag off. It is kept where it is declared, nothing is allocated for it, and a copy is a value of its own. Like every value type it is not an object: it is not converted to or from `object`.

```csharp
int? none = null;
int a = none.Value;        // .NET: InvalidOperationException
int b = (int)none;         // .NET: InvalidOperationException
```

- **The value of one that has none.** Nothing is checked by default: `none.Value` and `(int)none` give the default of the type (0, false, a struct of zeroes). With `--null-checks` they throw `InvalidOperationException`, as in .NET.
- **What is not there.** `&` and `|` on `bool?`, a conversion operator of a struct applied to a nullable value, `switch` over a nullable value, `+=` and `++` on a nullable value that an indexer or a property with accessors holds, `Equals(object)`, and the static class `System.Nullable`. Each is an error when the program is built, and says what to write.

Nullable reference types (`string?`, `#nullable enable`, `<Nullable>enable</Nullable>`, the `!` operator) are not part of CS2X and are refused when the program is built: every reference can be null.

The test programs are `Tests/Apps/Nullables` and, with the checks, `Tests/Apps/NullableChecks`.

The errors: `CS2X2001` for what "What is not there" lists (`CS2X1035` for `Equals(object)`), and `CS2X1009` for a nullable reference type.

## Generics

A generic type or method is compiled once for each combination of type arguments. The static fields of each are its own, as in .NET.

**A virtual method is not generic.** `CS2X2001`.

**A local function is not generic.** `CS2X2001`.

**`new T()` is refused.** `CS2X2001`.

**A type argument is not an interface.** `CS2X1030` ("Interfaces").

## Properties and indexers

A property is a field, or it is methods.

**A property whose accessors have no body is a field.** `{ get; }`, `{ get; set; }` and `{ get; private set; }`, each with or without an initializer, on an instance or `static`: a read or a write of the property is a read or a write of the field, and no accessor is called.

**A property with accessor bodies or an expression body is methods, as in C#, and so is an indexer.** A read calls the `get` method and a write the `set` method. Such a property can be `virtual`, `abstract` or an `override`, and it can implement a property of an interface.

**A property without bodies is not `virtual` or an `override`.** A field cannot be overridden. Give the accessors bodies, or write a virtual method. An `abstract` property is allowed: it has no field, and a subclass overrides it with accessor bodies. `CS2X1029`.

**The accessors of a property all have bodies or none has, and the `field` keyword of C# 14 is refused.** C# 14 gives a property a hidden field when one of its two accessors has no body or when a body uses `field`. CS2X has no such property: keep the value in a field the type declares. `CS2X1028`.

```csharp
public int Count { get; private set; }                              // a field
public int Twice { get { return total * 2; } }                      // a method
public virtual int Tag { get { return tag; } set { tag = value; } } // two methods, which a subclass can override
public virtual int Area { get; set; }                               // refused: CS2X1029
public int Size { get; set => field = value * 2; }                  // refused: CS2X1028
public int Logged { get; set { Console.WriteLine(value); } }        // refused: CS2X1028
```

A core library can give a field of another object a name of its own: a property with `[CS2X.NativeFieldName("path")]` has no storage and no accessor, and a read of it reads the field the path names. It is an instance property written `{ get; }` (`CS2X1038`); `DOCS.md` ("Collections") has the rest.

## Delegates and local functions

**A delegate calls one method.** Combining delegates with `+`, `+=`, `-` or `-=` is refused. `CS2X2001`.

**A delegate is not made from an instance method of a struct.** `CS2X2001`.

**A local function captures the locals and parameters around it and shares them, as in C#,** including a new variable for each round of a loop. That is what CS2X has in place of a lambda (`CS2X1003`). It does not capture the variable of a `catch` clause. `CS2X2001`.

**Two delegates made from the same method are not equal on every target.** .NET calls two delegates equal that were made from the same method and the same object.

| `d1 == d2` | .NET | C | Java | JS | Python | BrightScript |
|---|---|---|---|---|---|---|
| both made from the same static method | true | false | false | true | true | true |
| both made from the same method of the same object | true | false | false | false | true | true |

**On the Python and the BrightScript target a delegate does not know its delegate type.** `is`, `as` and a cast to a delegate type are true for every delegate, and `ToString()` of a delegate is `System.Delegate` ("What a target cannot tell apart").

## Tuples

**A tuple has two to seven elements.** A longer one is refused by the C# compiler (`CS8179`).

**Only tuples are deconstructed.** A `Deconstruct` method is not called: `var (x, y) = point;` is refused. `CS2X1008`.

**A tuple is not converted to another tuple type through a conversion operator the program declares.** `CS2X2001`.

## Statements

**`switch` is over an integer, a `char`, an enum, a `bool` or a `string`, with constants as labels.** `switch` over a `double` or another type is refused. `CS2X2001`.

**`foreach` is over an array, a string, or a type that declares a public `GetEnumerator()` itself.** `CS2X2001`. An interface is never the type of a value: a parameter of the type `IEnumerable<T>` is enumerated as the type of its argument.

**In a build without `try` and `catch`, a `catch` clause is never entered and `throw` ends the program.** A `finally` block still runs on every way out that is no exception. This is the BrightScript target only: the platform `roku-7.1`, or `--no-try-catch`. `DOCS.md` has it under "A program without try and catch".

## When a static constructor runs

.NET runs the static constructor of a type (and its static field initializers, which are part of it) when the type is first used. A CS2X program runs every static constructor of the program once when the program starts, before `Main`, on every target. No code asks whether one has run, so the use of a static member costs what the use of a variable costs.

The order is the same on every target, and the text of the program decides it:

1. Types run in the order in which they are declared: the core library first, then each project after the projects it references, the files of a project by path, the types of a file from top to bottom. The types made from one generic type run in the order of their full names.
2. A type that the static constructor of another type uses runs before that one. A static constructor uses a type when it, or anything it calls, reads or writes a static field of the type, calls a static method or a constructor of it, or makes a delegate from one of its static methods. Calls are followed through every method that can be reached: every override of a virtual method, and the method a delegate is made from.
3. Where types use each other in a circle, the type of the circle that rule 1 puts first runs last. The others find its static fields as they are before it has run: zero or null, or the value where the initializer is a constant (`static int Size = 8;`).

```csharp
public static class Needs { public static int Value = Later.Value + 1; }   // runs second: it uses Later
public static class Later { public static int Value = 10; }                // runs first
```

What differs from .NET:

- **Every static constructor runs, and before `Main`.** Also the one of a type that the program only uses on a path it never takes. What a static constructor prints comes before what `Main` prints, and it cannot depend on anything `Main` does. Only the types of the program count: a type nothing can reach from `Main` is not part of it.
- **The order does not depend on what the program does.** .NET runs them in the order of first use at run time. Two types that do not use each other run in the order they are declared, whichever `Main` uses first.
- **A circle.** .NET lets the type that is used first begin first; in CS2X the type declared first runs last (rule 3). Each type of the circle still sees the default values of the one that has not run.
- **An exception in a static constructor** is an unhandled exception at the start of the program. There is no `TypeInitializationException`, and no `try` in `Main` can catch it.
- **Threads.** They all run on the first thread, before any other thread exists, so no thread ever waits for a static constructor. A static constructor that starts a thread and waits for it, while the thread uses the type, hangs a .NET program for ever; in CS2X the thread reads the static fields as they are then, and the program goes on.

The test programs are `Tests/Runtime/StaticConstructorOrder` and `Tests/Runtime/StaticConstructorThread`, each with what CS2X prints (`expected.txt`) and what .NET prints (`dotnet.txt`).

## Numbers on each target

A number of a CS2X program is the number of its target, and it does what that number does. Nothing is written into a program to make a number overflow the way the C# type does, or to make `&`, `|`, `^`, `~`, `<<` and `>>` give what they give in C#: where a target has the type and the operator, the two agree, and where it has not, a value can leave the range of its C# type. This holds for every target, C included, and for those that are added. Where it matters, the program says so with a cast (see "By hand" below).

| | C | Java | JavaScript | Python | BrightScript |
|---|---|---|---|---|---|
| `int`: `+` `-` `*`, unary `-` | undefined behaviour where the result leaves the range | wraps around | wraps around | the number as it is | wraps around |
| `uint`: `+` `-` | wraps around | wraps around | the number as it is | the number as it is | the number as it is |
| `uint`: `*` | wraps around | wraps around | wraps around | the number as it is | the number as it is |
| `byte`, `sbyte`, `short`, `ushort`, `char`: `+=`, `-=`, `++`, `--` and the like | wraps around | wraps around | the number as it is | the number as it is | the number as it is |
| `long`: `+` `-` `*`, unary `-` | undefined behaviour where the result leaves the range | wraps around | wraps around | the number as it is | wraps around |
| `ulong`: `+` `-` `*` | wraps around | wraps around | wraps around | the number as it is | wraps around; from 2^63 up the result is a negative number |
| `<<` | the low bits; of `int` and `long` undefined behaviour where a bit is moved into or past the sign | the low bits | the low bits, as a signed 32-bit integer for `int` and `uint` | the number as it is | the low bits for `int`, `long` and `ulong`; the number as it is for `uint` |
| `&` `\|` `^` `~` | the value of the type | the value of the type | a signed 32-bit integer for `int` and `uint`: below zero where the highest bit is set | those of Python; `~` of an unsigned type is the value of its type | the value of the type; for a `ulong` from 2^63 up a negative number |
| `>>` | the value of the type | the value of the type | the value of the type | that of Python | of an `int`: zeros are moved in, so a negative number becomes a large one; of `uint`, `long` and `ulong` the value of the type |
| A shift count of the size of the type or more, or below zero | undefined behaviour (a count that is a constant: modulo the size) | the count modulo the size | the count modulo the size | the count as it is: `1 << 40` is 2^40, and a count below zero is `ValueError` of Python | of an `int`: an error of BrightScript that ends the program (a count that is a constant: modulo the size); of `uint`, `long` and `ulong`: the count modulo 64 |
| `float`: arithmetic | single precision | single precision | double precision | double precision | single precision |
| A cast the program writes: `(int)x`, `(byte)x`, `(uint)x` | the value of the type | the value of the type | the value of the type | the value of the type | the value of the type |
| `(float)x` | single precision | single precision | single precision | changes nothing | single precision |

- **C** has the integers and the `float` of C#, with the rules of C. An unsigned integer wraps around as in C#. Three things are undefined behaviour, and nothing is written or passed to a compiler to change that (no `-fwrapv`, no mask on a shift count):
  - an `int` or a `long` that leaves its range in `+`, `-`, `*`, the unary `-`, `+=`, `++` and the like;
  - a shift by a count that is the size of the type or more, or below zero (a count that is a constant is written as the count C# uses);
  - a left shift of an `int` or a `long` that moves a bit into or past the sign. GCC documents that it gives the low bits, and Clang and Visual C++ gave them in every test.

  What a program gets there depends on the compiler and on the code around it: in the tests a product of `int` that left its range was printed as 2147483650 by Clang, and `1 << 33` with the count in a variable gave 0 where C# gives 2. A program that relies on such a number computes it by hand, on the unsigned type (below). A small type (`byte`, `sbyte`, `short`, `ushort`, `char`) is computed as `int`, as in C#, and `+=` and `++` on it wrap around.
- **Java** has the integers and the `float` of C#, with unsigned operations for the unsigned types, and prints what .NET prints.
- **JavaScript** has one number, a double. An `int` is kept a 32-bit integer (`(x + y) | 0`, `Math.imul`), because that is the form in which an engine computes with integers: it is faster than the plain sum, so an `int` wraps around as in C#. A `long` or `ulong` is two such integers and wraps around as well. A product of `uint` is `Math.imul` too, since a double cannot hold the low bits of a large product. Every other result is the number as it is: `0u - 1` is -1, `uint.MaxValue + 1` is 4294967296, a `byte` of 250 plus 10 is 260, and a `float` has the digits of a double. A number is exact up to 2^53. `&`, `|`, `^`, `~` and `<<` are the operators of JavaScript, whose result is a signed 32-bit integer (adding `>>> 0` for a `uint` made a generator of shifts and exclusive ors three times as slow). For an `int` that is the value of C#. For a `uint` it is below zero where the highest bit is set: `flags | 0x80000000u` is a number below zero, and `(flags & 0x80000000u) == 0x80000000u` is false; write `(flags & 0x80000000u) != 0`, or cast (`(uint)(flags & 0x80000000u)`). `>>` of a `uint` is `>>>`, which reads its operand as a `uint` and gives one, and integer division gives a value in the range of its type. An element of an array is always in the range of its type, because an array of numbers is a typed array: the value is brought into range when it is stored.
- **Python** has one integer, which has no size, and one floating-point type, a double. A sum, a difference, a product, a negation and a left shift are the number as it is, however large. So a loop that relies on numbers that wrap around (a hash, a random number generator) computes with numbers that grow in every round: it gets slower and slower, and Python refuses to print a number of more than 4300 digits. `/` and `%` round towards zero as in C#, for values in the range of their type. `&`, `|`, `^` and `>>` are those of Python, which treats a negative number as one with endless leading ones, and `~` of an unsigned type is the value of its type.
- **BrightScript** has a 32-bit integer (`Integer`), a 64-bit integer (`LongInteger`), both signed and both wrapping around, a `Float` and a `Double`. It has no unsigned integer and nothing wider than 64 bits. An `int` and a `long` are those two integers and wrap around as in C#. The other integer types are the math oddities of this target:
  - **A `uint` is the 64-bit integer.** It holds every value of a `uint`, so a `uint` compares, divides, shifts right, converts and prints as in C#. It does not wrap around at 32 bits by itself: `uint.MaxValue + 1` is 4294967296, `0u - 1` is -1, `uint.MaxValue * uint.MaxValue` is -8589934591 (the product wrapped around at 64 bits), and `uint.MaxValue << 4` is 68719476720. A cast brings it back: `(uint)(all + 1)` is 0. `~` of a `uint` is the value of its type.
  - **A `ulong` is the signed 64-bit integer.** Its 64 bits are those of C#, so `==`, `!=`, `+`, `-`, `*`, `&`, `|`, `^`, `~`, `<<`, `>>` (which moves zeros in) and casts give the bits C# gives. What reads those bits as a number reads them signed, so a value from 2^63 up is a negative number: it prints as one (2^63 as -9223372036854775808, `ulong.MaxValue` as -1), it compares below every value under 2^63 (`big > 2` is false), `/` and `%` are the signed ones (2^63 divided by 2 is -4611686018427387904, `ulong.MaxValue / 2` is 0, and 2^63 `% 10` is -8), and it converts to `double` and `float` as the negative number. A `ulong` below 2^63 is as in C# in all of it.
  - **A small type** (`byte`, `sbyte`, `short`, `ushort`, `char`) is the 32-bit integer and does not wrap around at its size: a `byte` of 250 plus 10 is 260.
  - **`>>` of an `int` moves zeros in**, where C# keeps the sign: `-8 >> 1` is 2147483644. It is the value of C# for an `int` that is not negative.
  - **A shift of an `int` by a count that is not a constant and is 32 or more, or below zero,** is the error "Invalid Bitwise Shift." of BrightScript, which ends the program. A count that is a constant is written as the count C# uses.
  - A `float` is single precision, as in C#.

What reads a value that has left its range sees it as it is: a comparison, a division, a remainder, a right shift, a conversion to `double`, and `ToString`.

**By hand.** A cast of the program always gives a value of its type, on every target, also a cast to the type the value has already. That is how a program says where it relies on a number that wraps around. A signed number is computed on the unsigned type and cast back: an unsigned integer wraps around in C, and a cast after a signed overflow comes too late there, because the overflow itself is what is undefined.

```csharp
hash = (int)((uint)hash * 31 + (uint)value);     // a hash in an int
total = (long)((ulong)total * 31 + (ulong)item); // the same in a long
state = (uint)(state ^ (state << 13));           // a random number generator in a uint
seed = (ulong)(seed * 6364136223846793005UL + 1442695040888963407UL);
level = (byte)(level + 10);                      // instead of: level += 10;
int low = (total + ten) & 0xFF;                  // a mask does the same
int bit = 1 << (count & 31);                     // a shift count: the mask C# applies
int top = (int)((uint)value << 4);               // a left shift that reaches the sign
float product = (float)(a * b);                  // single precision (not on the Python target)```

On the Java, JavaScript, Python and BrightScript targets the cast alone is enough for a signed number as well (`hash = (int)(hash * 31 + value);`), since nothing is undefined there; it is the C target that needs the unsigned type. One cast at the end of a sum of products is enough: the low bits of `+`, `-`, `*`, `<<`, `&`, `|` and `^` do not depend on the bits above them. `/`, `%`, `>>`, a comparison and a conversion need the value in range, so cast before them. On the JavaScript target a total of `uint` values that is never cast loses its low bits beyond 2^53. The unsigned form costs nothing on C and Java; on JavaScript a cast to `uint` is `>>> 0` and one to `int` is `| 0`, and on Python each cast that can change the value is a mask (one that cannot, such as `(long)k` of an `int`, is `int(k)`). On BrightScript a cast to `uint`, `byte`, `ushort` or `char` is a mask (`and &hFFFFFFFF&`), a cast to `int` of a 64-bit integer is a call of a function of the runtime, and a cast that cannot change the value is not written. A cast to `ulong` gives the 64 bits of C#, which are a negative number from 2^63 up, as every `ulong` of this target.

`unchecked(...)` is accepted and changes nothing, on every target: no target has numbers that are checked, so there is nothing to turn off (`checked` is refused when the program is built).

A hash code (`GetHashCode`) is the one of its target as well. It need not be the number .NET gives, nor the one another target gives: equal values have equal hash codes while a program runs, and that is all a program can rely on.

The options that turn checks on are not part of this: `--arithmetic-checks` still raises the exceptions of C# for a division by zero and for the smallest integer divided by -1.

The test program is `Tests/Runtime/Numbers`: the same computations as they come and by hand, with what .NET prints (`dotnet.txt`, which is also what Java prints, `expected.txt`) and what the JavaScript, the Python and the BrightScript target print (`expected.js.txt`, `expected.python.txt`, `expected.brightscript.txt`). Its part by hand prints the same on every target but BrightScript, where it is the same but for a `ulong` from 2^63 up, which prints as a negative number, and for the text of a `float` (see "Number text (BrightScript target)"). On the BrightScript target the first part of the program ends at a shift of an `int` by a count of 40 (`exitcode.brightscript.txt`), and `Tests/BrightScript/Unsigned` is the test program for `uint` and `ulong` there, with what .NET prints in `dotnet.txt`. For the C target the program is built without its first part (`Tests/Runtime/NumbersByHand`), which has no expected output there. The test applications `Arithmetic`, `CompoundValues`, `IntSums` and `Nullables` have their own expected output for the JavaScript and the Python target for the same reason, `Arrays` and `Threads/ThreadCompoundValues` for the Python target. For the BrightScript target eleven test applications have their own expected output (`expected.brightscript.txt`): `ArgumentChecks`, `Arithmetic`, `ArrayResize`, `Arrays`, `CompoundValues`, `CompoundWrites`, `IntSums`, `Long`, `Nullables`, `Strings` and `Unwinding`, for the numbers above and for the text of a number. `Tests/Apps/IntSums`, which is about sums of `int` that leave their range, is not run on the C target, and `Tests/Apps/Long`, which is about 64-bit integers from its first line to its last, is not run on the Python target. `Tests/Apps/GarbageCollection`, which makes eight million objects, is not run on the BrightScript target: the simulator the tests run in is too slow for it. The other test applications compute a signed number that wraps around by hand.

### A `double` or `float` converted to an integer it does not fit in

.NET gives the nearest value of `int`, `uint`, `long` and `ulong`. A CS2X program gives what its target gives:

| | .NET | C | Java | JavaScript | Python |
|---|---|---|---|---|---|
| `(int)1e20` | 2147483647 | undefined behaviour | 2147483647 | 1661992960 | 100000000000000000000 |
| `(long)1e20` | 9223372036854775807 | undefined behaviour | 9223372036854775807 | -9223372036854775808 | 100000000000000000000 |
| `(uint)(-1.0)` | 0 | undefined behaviour | 4294967295 | 4294967295 | -1 |
| `(byte)300.0` | 44 | undefined behaviour | 44 | 44 | 44 |
| `(int)double.NaN` | 0 | undefined behaviour | 0 | 0 | `ValueError` of Python |

On the BrightScript target a `double` or `float` converted to `int` or `long` that does not fit is the largest or the smallest value of the type, as in .NET ("Number text (BrightScript target)"). In a shader the conversion is not defined ("What a shader does differently (HLSL target)").

### A 64-bit integer to `double` or `float` with an older Visual C++ (C target)

The C target writes a conversion between a 64-bit integer and a `double` or `float` as a plain C cast, which is the fastest form, and the C compiler decides what it does. Two older Visual C++ compilers give other results than .NET. `-c msvc` uses them for the older Windows platforms, because it takes the newest Visual C++ on the machine whose libraries are made for the platform (`cs2x toolchains` shows which). GCC, Clang, Visual C++ 14.52 (Visual Studio 2026), the compilers of `wasm-2.0`, `asmjs`, `nacl-37` and `pnacl-37`, the JavaScript target and the Java target give the results of .NET. So does the Python target for a `double`; its `float` is another matter (see "Floating point (Python target)").

**Visual C++ 14.16 (Visual Studio 2017), the compiler for `win-xp` on x64: a `ulong` of 2^63 or more is rounded twice on its way to a `double` or a `float`.** With and without `--debug`. A `ulong` below 2^63 and every `long` are converted as in .NET.

```csharp
ulong value = 0x8000000000000401;   // 2^63 + 1025
double result = value;
// .NET:              9223372036854777856   (2^63 + 2048, the double nearest to the value)
// Visual C++ 14.16:  9223372036854775808   (2^63)
```

**Visual C++ 14.44 (Visual Studio 2022), the compiler for `win-7` on x64: in some loops a `long` or `ulong` that is converted to `double` and straight back keeps its value**, where .NET gives the value rounded to the 53 bits a `double` holds. Only in an optimized build: with `--debug` the results are those of .NET. A conversion outside a loop was never seen to differ.

```csharp
int same = 0;
for (int k = 0; k < 1000; k++)
{
    long value = (long)Next();                  // 1000 random 64-bit values
    if ((long)(double)value == value) same++;   // true only for a value that a double holds exactly
}
// .NET:              same is 6
// Visual C++ 14.44:  same is 1000
```

`win-xp` and `win-7` for x86 are built with the same two compilers for x86 processors. They were not checked: the machine these results come from runs no x86 program. The conversions are in the test program `Tests/JS/LongRounding`, which runs on the JavaScript target, and in its copy `Tests/Java/LongRounding`, which runs on the Java target.

### Floating point (Python target)

- **A `float` is a `double` inside.** Python has one floating-point type, so arithmetic on `float` is done in double precision and is not rounded to single precision after each operation. A `float` is rounded to single precision where it is written as a constant and where it becomes text (`ToString`, `Console.WriteLine`). So a `float` can hold more digits than in .NET, and one beyond the range of a `float` is not infinity before it is printed.

```csharp
float f = 16777216f;
float g = f + 1f;
Console.WriteLine(g == f);   // .NET: True (a float cannot hold 16777217).  Python target: False
Console.WriteLine(g);        // both: 16777216
float third = 1f / 3f;
Console.WriteLine(third * 3f == 1f);   // .NET: True.  Python target: False
```

  A `long` or `ulong` converted to `float` is likewise the `double` nearest to it, not the `float`, and a cast to `float` changes nothing. The test program is `Tests/Runtime/Numbers`.
- **What .NET answers with infinity or NaN is an error of Python** where Python has one: a floating-point division by zero (`ZeroDivisionError`), a floating-point remainder by zero and `Math.Sqrt` of a negative number (`ValueError`), and `Math.Pow` with a result too large for a `double` (`OverflowError`). Nothing is tested before the operation, with or without the check options. The error is not an exception of C#: no `catch` of the program sees it, `finally` blocks run, and a program it ends prints the traceback of Python and ends with exit code 1. Infinity and NaN themselves are values of Python as of .NET, and arithmetic that overflows gives infinity (`double.MaxValue * 2`). The test program is `Tests/Python/FloatErrors`; the test application `Tests/Apps/Arithmetic` divides 0.0 by 0.0 and ends there on this target (`expected.python.txt`, `exitcode.python.txt`).
- **A `double` or `float` converted to `int`, `uint`, `long` or `ulong` that does not fit in it** is that whole number, outside the range of the type, as every integer of this target can be; .NET gives the nearest value of the type. Infinity and NaN converted to an integer are `OverflowError` and `ValueError` of Python. A cast to a smaller integer type (`byte`, `short`, `char` and the like) keeps the low bits, as in .NET.

### Number text (BrightScript target)

The text of a number (`ToString()`, `Console.WriteLine`, a number in a string concatenation) is the one BrightScript gives, which a Roku device makes in its own code; a text made digit by digit by the program would cost a loop for each number. Integers, 64-bit ones included, have the text of .NET. A `double` and a `float` have at most six significant digits and the exponent form of C:

```csharp
Console.WriteLine(1.0 / 3.0);       // .NET: 0.3333333333333333    BrightScript target: 0.333333
Console.WriteLine(123456789.125);   // .NET: 123456789.125         BrightScript target: 1.23457e+08
Console.WriteLine(0.1 + 0.2);       // .NET: 0.30000000000000004   BrightScript target: 0.3
Console.WriteLine(1e21);            // .NET: 1E+21                 BrightScript target: 1e+21
Console.WriteLine(1.0 / zero);      // .NET: the infinity sign     BrightScript target: inf
Console.WriteLine(100.0);           // both: 100
Console.WriteLine(1.5f);            // both: 1.5
```

The value itself has all its digits: a `double` is 64 bits and computes as in .NET, and only its text is short. A `uint` that is converted to `double` prints as one (`(double)uint.MaxValue` is `4.29497e+09`).

A `double` or `float` converted to `int` or `long` that does not fit is the largest or the smallest value of the type, as in .NET.

## Without the checks

**Nothing is checked unless the build asks for it.** The exceptions below are thrown only with the option named, and with the option each is thrown and caught as in .NET. `--checks` turns all five on. The options are in `DOCS.md` ("Checks (off by default)").

| .NET throws | Only with | Without the option |
|---|---|---|
| `NullReferenceException` | `--null-checks` | C: undefined behaviour. Other targets: an error of the target that no `catch` catches. |
| `IndexOutOfRangeException` | `--bounds-checks` | C: undefined behaviour. JavaScript: reading gives `undefined`. Java, Python: an error of the target. BrightScript: reading gives null. |
| `InvalidCastException` | `--cast-checks` | C: undefined behaviour. Other targets: what the target does. |
| `DivideByZeroException`, `OverflowException` for the smallest integer divided by -1 | `--arithmetic-checks` | C: undefined behaviour. Other targets: what the target gives. |
| Exceptions for wrong arguments of library methods | `--argument-checks` | The method does not test them. |

`is` and `as` test the type in every build. On the Java target what Java itself finds without the checks (a null reference, an index out of range, a wrong cast, an integer division by zero) is an error of Java: no `catch` of the program sees it, `finally` blocks run, and a program it ends prints the stack of Java and ends with exit code 1.

### Without the checks (Python target)

A build without a check option has no checks, as on every target. What the check would have caught is undefined behaviour in a C program. In a Python program it is one of these, and none of them is an exception of C#: an error of Python goes past every `catch` of the program, runs its `finally` blocks, and ends the program with the traceback of Python and exit code 1.

| Without | What happens |
|---|---|
| `--null-checks` | Using a null reference is `AttributeError` or `TypeError` of Python. A call of a method that does not use its object runs; the error comes where a field is read. |
| `--bounds-checks` | An index past the end of an array or a string is `IndexError` of Python. A negative index counts from the end, as in Python: `a[-1]` is the last element. A new array with a negative length is empty. The test program `Tests/Options/StringEnd`, which reads the character at the length of a string, has its own expected output for this target. |
| `--cast-checks` | A wrong cast does nothing where it is written; the object is used as it is, and the error of Python comes where a member it does not have is used. |
| `--arithmetic-checks` | An integer division or remainder by zero is `ZeroDivisionError` of Python. The smallest `int` or `long` divided by -1 is the positive number, outside the range of the type. |

### Without the checks (BrightScript target)

A build without a check option has no checks, as on every target. What the check would have caught is undefined behaviour in a C program. In a BrightScript program it is the answer BrightScript gives, or an error of BrightScript. Such an error is not an exception of C#: it goes past every `catch` of the program, runs its `finally` blocks, and ends the program with the message of BrightScript (on a device on the debug console; with `--run` on standard error, with exit code 1).

| Without | What happens |
|---|---|
| `--null-checks` | Reading a field of a null reference, or calling a virtual method of it, is an error of BrightScript ("'Dot' Operator attempted with invalid BrightScript Component or interface reference"). A call of a method that is not virtual and does not use its object runs. |
| `--bounds-checks` | An array of BrightScript is as long as what was stored into it. Reading an element past the end, or at a negative index, gives null; for an element that is a number or a struct the error of BrightScript comes where the value is used ("Type Mismatch"). Storing past the end makes the array longer, and the elements between are null. Storing at a negative index stores nothing. The character past the end of a string is the character 0. A new array with a negative length is empty. |
| `--cast-checks` | A wrong cast does nothing where it is written; the object is used as it is. A field it does not have reads as null, and calling a method it does not have is an error of BrightScript. |
| `--arithmetic-checks` | In the simulator a division of an `int` by zero is 2147483647 and its remainder is not a number, the smallest `int` divided by -1 is 2147483647, and a division of a `long`, `uint` or `ulong` by zero ends the simulator. What a Roku device does there was not run; BrightScript has an error "Divide by Zero" for it. |

The test program is `Tests/BrightScript/Errors`.

## A field or an array element passed by reference (Java, Python and BrightScript targets)

Java, Python and BrightScript have no reference to a variable. A `ref` or `out` argument that is a local is kept in a holder object (in Python a list of one element, in BrightScript an array of one element), and the method works on the local itself. A field, a static field or an array element is copied into a holder for the call and copied back when the call ends, however it ends. A program sees it when the variable is read or written by another way while the call runs:

```csharp
static int total;
static void Add(ref int sum) { sum += 5; Console.WriteLine(total); }
Add(ref total);
// .NET:                     prints 5: sum is total
// Java, Python and BrightScript targets:  prints 0: total is written when Add returns
```

`Interlocked` and `Volatile` are not such calls: they work on the field or the element itself. A method of the program that takes a `ref` parameter and passes it on to `Interlocked` works on the holder, so it is atomic for a local and not for a field of an object that several threads share. On the BrightScript target a struct that is passed by reference is passed itself, as an object is, so the method works on the field or the element as in .NET; it is a number, a string or a reference that is copied.

## What a target cannot tell apart

Where a target has no way to tell two things apart that .NET tells apart, the program gets the answer of the target.

### What C cannot tell apart (C target)

- Two delegates are equal when they are the same object. .NET also calls two delegates equal that were made from the same method and the same target.

### What JavaScript cannot tell apart (JS target)

- A string is a value of JavaScript, not an object: two strings with the same text are always the same string to `ReferenceEquals` and to `==` on two strings typed `object`.
- Two delegates made from the same static method are equal, as in .NET. Two made from the same method of the same object are not, where .NET says they are.

### What Java cannot tell apart (Java target)

- An array of an unsigned integer type is the Java array of the signed type of that size: `object o = new int[1]; o is uint[]` is true, where .NET says false. The same holds for `byte[]` and `sbyte[]`, and for `long[]` and `ulong[]`. A `ushort[]` is the Java array of `char`, so it is a `char[]` as well, and not a `short[]`.
- Two delegates are equal when they are the same object. .NET also calls two delegates equal that were made from the same method and the same target.

### What Python cannot tell apart (Python target)

- A delegate is a function or a bound method of Python, which does not know the delegate type it was made for: `is`, `as` and a cast to a delegate type are true for every delegate, and `ToString()` of a delegate is `System.Delegate`. Two delegates are equal when they call the same method of the same object, as in .NET.
- An array knows its element type only in a program that asks for the type of an array (`is`, `as` or a cast to an array type, or an array of a class stored in an array variable of a base class). `ToString()` of an array is `System.Object[]` in a program that does not.
- Two strings with the same text may or may not be the same object, as in .NET, but not in the same cases: `ReferenceEquals` and `==` on two strings typed `object` are the identity of Python.
- `GetHashCode()` is the hash of Python, in 32 bits: other numbers than in .NET.
- `Thread.Yield()` always returns true.

### What BrightScript cannot tell apart (BrightScript target)

- An array is an `roArray`, which does not know the type of its elements: `is`, `as` and a cast to an array type are true for every array, and `ToString()` of an array is `System.Object[]`. `Array.Copy` between two arrays typed `System.Array` copies what is there.
- A delegate does not know the delegate type it was made for: `is`, `as` and a cast to a delegate type are true for every delegate, and `ToString()` of a delegate is `System.Delegate`. Two delegates are equal when they call the same method of the same object, as in .NET.
- A string is a value of BrightScript, not an object: two strings with the same text are always the same string to `ReferenceEquals` and to `==` on two strings typed `object`.
- A string cannot hold the character U+0000: one in a string of the program is not there (`"a\0b".Length` is 2).
- `GetHashCode()` of a string is the CRC-32 of its text, and of an object a number counted up from 1 the first time it is asked for: other numbers than in .NET. The hash code of an array is 0.
- `Thread.Yield()` returns false in a program that cannot start a thread. In one that can it returns true when another thread began and ran because of the call.
- `Math.Sin` and `Math.Cos` are the `Sin` and `Cos` of BrightScript, which compute in single precision. `Math.Sqrt` and `Math.Pow` are its `^`, in double precision.

## Where the Python target takes the fast form (Python target)

No target has to do what .NET does with a primitive in a rare case, and none is made slower for one. The Python target takes the fast form wherever the exact one would cost time in every operation and only tells in such a case. "Numbers on each target", "Floating point (Python target)", "Without the checks (Python target)", "What Python cannot tell apart (Python target)" and the section that follows are the list. A `double` is the same 64 bits as in .NET, and integer division and remainder round towards zero as in C#.

### A struct argument and another thread (Python target)

A struct that is passed by value to a function that only reads it is not copied: the function reads the caller's value.

One thread cannot tell that from a copy. The value is passed without a copy only where the function, and everything it calls, stores into nothing but its own variables, so that nothing it does can change what the argument was taken from: not through an object, a static, an array or a `ref` it also has, and not through a method, a delegate or a `Dispose` it runs. A later argument of the same call that changes anything, and a call through a delegate or a virtual method, get a copy as well. What such a function copies, keeps or returns is a value of its own. The test applications are `Tests/Apps/StructArguments` and `Tests/Apps/StructAliases`.

Several threads cannot tell either, in a program whose threads take a lock around what they share. Where one thread passes a struct while another changes it without a lock, the function can see the change after the call began; in .NET it is the copy that can be half changed.

## Threads

`Thread`, `lock`, `volatile` and `[ThreadStatic]` work as in .NET on the C, Java and Python targets. The thread options, and what the threads of a program are on each target, are in `DOCS.md` ("Threads", and the section of each target).

**The JS target has no threads.** A program that can start one is refused (`CS2X4001`).

**The BrightScript target runs the threads of a program on one thread, one after another.** A thread that has begun runs on top of the one that started it. A program that needs more than that stops with a message. The same holds for the C target on the platform `asmjs`. `DOCS.md` has it under "Threads (BrightScript target)".

**`Monitor.Wait` and `Monitor.Pulse` without holding the lock do nothing.** They throw only with `--argument-checks`.

**No thread waits for a static constructor** ("When a static constructor runs").

## Collections

Only what a C# programmer meets in the language is here. The collection types, their layouts and backing arrays, and what a collection does when it is changed while it is walked are in `DOCS.md` ("Collections", "Dictionaries and sets").

**The non-generic collections do not exist.** Naming a type of the namespace `System.Collections` (`IEnumerable`, `IEnumerator`) is refused (`CS2X1037`), and the core library has no `ArrayList` or `Hashtable`.

**A struct that is the key of a `Dictionary` or an element of a `HashSet` declares `Equals(T)` and `GetHashCode()`.** `CS2X1039`.

## Native code

**An `extern` member is what `[CS2X.Native("...")]` names in the language of the target.** A program's own code may declare one on every target, as the core library does. CS2X writes what the attribute names and nothing else: it declares nothing and includes or imports nothing for it, and it does not check that the target has it. A name the target does not have is an error of the compiler of the target or of the run, not of CS2X.

| Target | What the attribute names |
| --- | --- |
| C | A C function or macro, called with the arguments: `[CS2X.Native("floor")]`. |
| JS | A function, called with the arguments: `[CS2X.Native("parseInt")]`. Anything that is not one identifier is JavaScript text, in which `$0`, `$1` and so on are the operands: `[CS2X.Native("Math.max($0, $1)")]`. Text uses each operand once, in order, and has no `long` or `ulong`, which is two numbers in JavaScript: name a function for those. |
| Java | A static method under its full name, called with the arguments: `[CS2X.Native("java.lang.Math.max")]`. Anything else is Java text with `$0`, `$1`: `[CS2X.Native("$0.toUpperCase()")]`. Text uses each operand once, in order. |
| Python | A function, called with the arguments: `[CS2X.Native("max")]`. Anything that is not one identifier is Python text with `$0`, `$1`: `[CS2X.Native("$0.upper()")]`. Text uses each operand, and the first use of each is in order. |
| BrightScript | A function, called with the arguments: `[CS2X.Native("Len")]`. Anything that is not one identifier is BrightScript text with `$0`, `$1`: `[CS2X.Native("Asc(Mid($0, $1, 1))")]`. Text uses each operand, and the first use of each is in order. |
| HLSL | An HLSL function, called with the arguments: `[Native("fwidth")]` on a static method. |
| GLSL, Metal | A function of the language, called with the arguments, or text in which `$1`, `$2` and so on are the arguments: `[Native("fwidth")]`, `[Native("clamp($1, 0.0, 1.0)")]`. |

The operands are the arguments, after the instance when the method has one. Text takes no parameter by reference. On JS, Python and BrightScript a name that starts with `cs2x_` is a function of the runtime of the core library and must be in it.

**In a shader project a member may say what it is in each shader language, side by side.** `[Hlsl("frac"), Glsl("fract"), Msl("fract")] static extern float Fraction(float value);` is `frac` in a build for HLSL and `fract` in one for GLSL or Metal. A build reads the attribute of its own language (`[Hlsl]`, `[Glsl]`, `[Msl]`), and `[Native]` where the member has none, so `[Native]` is what a member is in every language that is not named: `[Native("floor"), Glsl("ceil")]`. Each has the forms of `[Native]` for its language and may stand wherever `[Native]` may: on a method, a constructor, a property, a struct and a field. A member that has none of them for the language of the build is refused (`CS2X1040`). The core library of the shader targets is written this way.

**An `extern` property has the attribute on itself or on each accessor.** On the property it names what both accessors are, which fits a property that is only read: `[CS2X.Native("Math.PI")] static extern double Pi { get; }`. A property that is read and written has an attribute on each accessor, and the value written is the last operand: `static extern int Counter { [CS2X.Native("counter_get")] get; [CS2X.Native("counter_set")] set; }`. On Java, where a name alone is a static method, a field or a constant is text: `[CS2X.Native("(java.lang.Integer.MAX_VALUE)")]`. On HLSL the attribute of an instance property names the members it reads and writes: `[Native("rgb")] extern Float3 Color { get; set; }`.

**An `extern` constructor makes a value of the target, so its type has the attribute as well.** `[CS2X.Native("java.lang.StringBuilder")]` on a class says that the class is that type of Java and not one CS2X writes, and `new` of it is what the attribute of the constructor names: `[CS2X.Native("new java.lang.StringBuilder()")]`. On C the type is a struct, the C type of that name, the constructor a function that returns one, and a field with the attribute the member of that name. On HLSL it is a type of HLSL and its constructor: `[Native("float4")]` on both. An `extern` constructor of a type without the attribute would make something that is not the type CS2X writes, and is refused: on JS, Java, Python, BrightScript and HLSL wherever it is declared (`CS2X1041`), on C where `Main` reaches it (`CS2X2001`).

**On C a project brings the C that its attributes name.** A `CS2XNativeHeader` item of the project file is a header that becomes part of the program, and a `CS2XNativeSource` item a C file that is compiled with it. Without them, a program can name only what the header of the runtime of the core library declares, `<math.h>` among it. The other targets take files of native code from their core library only.

**An `extern` member without the attribute has nothing to be written as.** It is refused: on JS, Java, Python, BrightScript and HLSL wherever it is declared (`CS2X1040`), on C where `Main` reaches it (`CS2X2001`).

## A program built as a library

A program can be built as a library that the program of a host embeds (`--output-type library` or `library-source`, on every target but the shader targets; `DOCS.md`). It still has its `Main`, which the host runs. The rules here hold in every build, also that of an executable, where nothing is exported.

**A method a host calls is a static method with `[UnmanagedCallersOnly(EntryPoint = "name")]`.** It is exported under exactly that name. A method with the attribute and without `EntryPoint` is not exported, as in .NET. The attribute has no `CallConvs`, which .NET has: the calling convention is the one of C on the platform (on a target whose library is its source in another language, the method is a function of that language), and naming `CallConvs` is an error of the C# compiler (`CS0246`).

**What a host passes and gets back is a number, a `bool`, a `char`, an enum or a struct of those.** The C# compiler refuses the rest, as it does on .NET: a string, an array, an object or a struct with one of them in it (`CS8894`), a parameter with `ref`, `in` or `out` (`CS8977`), a generic method or a method of a generic type (`CS8895`), and a method that is not static (`CS8896`). No header and no other description of an exported method is written: the host has to know its signature.

**C# code does not call an exported method.** `CS8901`, as on .NET.

**The name is one a host can call the method by.** `CS2X1067`. It is letters of ASCII, digits and `_`, and does not begin with a digit. It is not a name the library has itself: `CS2X_Main`, `CS2X_Shutdown`, `main`, a name that begins with `cs2x` in any case, a name that begins with `GC_`. And it is the name of one method: two methods of one project with one name are both reported, and two of different projects are reported by the compiler when a library is built (`CS2X2001`). A name the language of the library cannot have for a function is refused when the library is written, by the emitter of its target: a word of C or a name of the C library in a library of the C target, a word of Java or a method every Java class has in a library of the Java target, a word of Python or a name of Python the file uses in a library of the Python target, a member every JavaScript object has in a library of the JS target, a word or a function of BrightScript, a name a channel starts with or the name of another exported method in another case in a library of the BrightScript target (`DOCS.md`).

**A local function is not exported.** `CS2X1068`. C# lets a static local function have the attribute; with `EntryPoint` it is refused, since a host has nothing to call it by. Without `EntryPoint` it is a local function like any other.

**`Environment.HasShutdownStarted` says whether the host asked the program to end.** It is true once the host has called `CS2X_Shutdown`, and the program then ends itself by returning from `Main`. In a program built as an executable it is always false. On .NET it is true while the runtime is shutting down.

## The Micro runtime (C target)

A C program that references the core library `CS2X.CoreLib.C.Micro` in place of `CS2X.CoreLib.C` has no garbage collector. An object is allocated where the program makes it and lives until the program frees it with `GC.Free(object)`; nothing else ever frees it. `DOCS.md` ("The Micro runtime (C target)") has how a project uses it and what its core library holds.

The rules below are for such a program only. Every object that is made has an owner that frees it: the program, or the compiler. What neither could free is refused. The rules are about making objects, not about freeing them: that an object the program owns is freed, freed once and not used afterwards is the program's, as in C.

**What makes a new object** is `new` of a class or of an array, a method that becomes a delegate, `+` of strings that is not a constant, an interpolated string, the text of a value that is joined to a string, the array of a `params` parameter whose arguments are listed, and a call of a method marked `[CS2X.ReturnsNew]`.

**The program owns a new object where it stores it,** and frees it with `GC.Free`: as the value a variable or a field is declared with, as the value of an assignment (to a variable, a field, an array element, a property or an indexer), as an element of the initializer of an array it owns, as what is returned and as what is thrown.

**The compiler owns a new object that nothing takes,** and frees it when the expression it stands in has been evaluated: an argument (`Print(a + b)`, `Take(new Item())`), an operand (`a + b + c` makes a string in the middle), a receiver (`new Reader().Read()`), a result that is not used. The expression is the whole expression of a statement, a condition or an initializer, and its value is taken before anything is freed. Such an object is lent to what it is passed to: a method that keeps it, or returns it, is left with a freed object.

**A parameter marked `[CS2X.Keeps]` takes a new object over.** The method keeps the object or frees it, and the compiler does not: `list.Add(new Item())`, `new InvalidOperationException("failed at " + line)`. The mark is a promise of the method that nothing checks, and it is read from the method that is called.

**A method that returns a new object is marked `[CS2X.ReturnsNew]`.** Every call of it is treated like `new`. An override of a marked method is marked by that, and an operator a program declares is marked the same way. A method without the mark that returns a new object is refused (`CS2X1060`). The mark is a promise of the method that nothing checks: it must never return an object something else still refers to. `ToString()` is marked, so its result is always a new string, also of a string.

**A `switch`, a `foreach` and a `using` statement are not given a new object directly.** The statement goes on using the object after its expression, when the compiler would have freed it, and the program has no name to free it by: `foreach (int n in MakeArray())`, `using (new Scope())`, `switch (a + b)`. Store it in a variable first. `CS2X1059`.

**A string is not joined in place.** `text += more` would leave the text the variable had with no name. Join into a new variable, free the old text, and assign. `CS2X1061`.

**A local function does not use the variables of the method around it,** nor `this`: what the two share would be kept in a hidden object. It takes what it needs as parameters. `CS2X1064`.

**There is no `catch`.** `CS2X1065`. Nothing that is thrown is caught: a `throw` reports the exception, as an exception nothing caught is reported everywhere, and ends the program with exit code 1. An exception that is caught would pass methods and expressions that had allocated objects, and nothing could free those. A program tests for an error before it happens and returns a result. `throw` itself stays, for what a program cannot go on after, and so do the checks a build asks for, which end the program the same way.

**`try` with `finally`, and `using`, run their block on every way out that is no throw:** the end of the body, and a `return`, `break`, `continue` or `goto` out of it. They do not run for a throw, since the program ends there.

**`foreach` needs an enumerator that is a struct.** Over an array and a string it is an index loop, as everywhere. A collection whose `GetEnumerator()` returns an object is refused. `CS2X1066`.

**`GC.Free` does nothing for a string literal** and for `null`. A literal is static data of the program, so a string can be freed without knowing where it came from.

**Threads are those of the platform.** `Thread`, `lock`, `Lock`, `Monitor` with `Wait` and `Pulse`, the events, `Interlocked`, `Volatile`, `volatile` and `[ThreadStatic]` are there. What differs from the C target with a collector:

- A `Thread` keeps the delegate it is made with, and `Dispose()` frees the delegate and the thread. It is only for a thread that was never started or has ended. A `Lock` and an event are freed with `Dispose()` as well, which .NET does not have for a `Lock`.
- What a thread allocates is the program's, whichever thread frees it. The `[ThreadStatic]` fields of a thread are gone when the thread ends; an object such a field refers to is the program's.
- `Thread.CurrentThread` of the first thread is the runtime's and is not freed.
- Something a thread throws ends the program, as on the first thread.
- Only the nested kind of thread emulation exists, for a platform without threads (`asmjs`). `--thread-emulation=stackful` is refused.

**A `Dictionary<TKey, TValue>` gives a key it has back,** with `Remove(key, out storedKey, out value)`, which .NET does not have: the key the dictionary kept is an object the program frees, and it need not be the one that was passed. `Keys` and `Values` are structs. `Add`, `TryAdd` and the indexer keep the key and the value; a new key written there that the dictionary has already is stored nowhere and so is left, so such a key is made in a variable first.

**What the runtime does not have.** No `HashSet`, no `System.Threading.Tasks.Parallel`, no vector types and no `String.Format` yet: a program that names them does not compile. `List<T>` and `Dictionary<TKey, TValue>` are the collections. A tuple and a nullable value type have no `ToString()`.

## HLSL shaders

A shader project is a library without `Main`. Every rule above holds for it (no lambdas, no pattern matching, no unsafe code), and these hold as well. Each is an error when the project is transpiled. How a shader is written as HLSL is in `DOCS.md` ("The HLSL target").

**A class is a shader (it derives from `CS2X.Shader`) or a static class.** `CS2X1050`.

**A class is never the type of a value, and nothing is made with `new` but a struct.** `CS2X1051`.

**A shader has no `try`, `throw`, `lock`, `using`, `goto`, `foreach`, `is`, delegates, local functions or text.** An array is made only where a local is declared, it is not stored in another variable, and two arrays are not compared. `CS2X1052`.

**A function does not call itself, directly or through other functions.** `CS2X1053`.

**What the version of HLSL the project is built for does not have is refused,** with an error that names the version. Where the vertex and the pixel functions are built for different versions (`--arch-vs`, `--arch-ps`, for Direct3D 9), each function, and what it calls, is held to the version of its own stage: a function both stages call has to fit both. `CS2X1054`.

**The types are `bool`, `int`, `uint`, `float`, `double`, the vectors and matrices of CS2X, enums, and structs of those;** `long` and `ulong` from HLSL 6.0 on. `byte`, `sbyte`, `short`, `ushort`, `char`, `string`, `decimal` and nullable values are refused. An array is a local made where it is declared with a length that is a constant, or a field; it has one dimension, its elements are numbers, vectors, matrices or structs of those, and it is not a parameter or a return value (but for the vertices a geometry function reads and the control points of a patch, below). `CS2X1055`.

**A stage function (`[Vertex]`, `[Pixel]`) reads and returns the structs of its stage.** `CS2X1056`. **Each field of such a struct names its semantic,** and not one of the other stage. `CS2X1057`.

**A compute function (`[Compute(x, y, z)]`) returns nothing and reads the numbers of its thread alone.** The attribute says how many threads a group has in each direction. A parameter is one of the four numbers a thread is told, each named by its attribute: `[DispatchThreadId]` (a `UInt3`: the thread among all that run), `[GroupThreadId]` (a `UInt3`: the thread in its group), `[GroupId]` (a `UInt3`: the group) and `[GroupIndex]` (a `uint`: the thread in its group as one number, `z * sizeX * sizeY + y * sizeX + x`). Refused: a value that is returned, a parameter without one of the four attributes, with two of them, with the type of another one, or passed with `ref` or `out`, a number given twice, one of the four attributes anywhere but on a parameter of a compute function, a group size below 1, above 1024 in x or y, above 64 in z, or of more than 1024 threads together, a second compute function in a class, a compute function in a shader with a vertex or a pixel function, and a method that is both. An override of a compute function may leave the attributes to the method it overrides. `CS2X1056`. Compute functions are of HLSL 5.0 and later (`CS2X1054`). **What only a pixel function has is not for a compute function**: `Discard` and `Clip` in what it runs are refused where the shader is written (`CS2X9001`, `CS2X9501`; for HLSL by the compiler, `CS2X8003`), and so each compiler refuses `Ddx` and `Ddy` there. A texture is read with `SampleLevel` or `Load`: fxc, and dxc before HLSL 6.6, refuse `Sample` in a compute function, and GLSL and the Metal Shading Language read the first level with it.

**A geometry function (`[Geometry(MaxVertexCount = n)]`) returns nothing: it reads the vertices of one primitive and appends vertices to a stream** (`DOCS.md`, "Geometry functions"). It runs between the vertex function and the pixel function of its shader, once for each primitive that is drawn. Its parameters are:

- **The vertices of the primitive**: an array, passed by value, of the struct the vertex function of the shader returns (a struct marked `[VertexOutPixelIn]`), with `[ArrayLength(n)]`, which says the primitive as HLSL does: 1 is a point, 2 a line, 3 a triangle, 4 a line with the two points beside it, 6 a triangle with the three points beside it. It is the one array that is a parameter, and it is read alone.
- **The stream it appends to**: a `PointStream<T>`, a `LineStream<T>` or a `TriangleStream<T>`, passed by value, where `T` is a struct marked `[VertexOutPixelIn]`: what the pixel function reads. `Append(vertex)` appends a vertex, and `RestartStrip()` ends the strip of lines or triangles, so that the next vertex begins a new one. A stream is the parameter of a geometry function and nothing else: no field, no local, no parameter of another function, no value that is returned or stored (`CS2X1058`; a `T` that is no such struct is `CS2X1055`).
- **Optionally the number of the primitive**: a `uint` marked `[PrimitiveId]`, passed by value.

`MaxVertexCount` is the most vertices one run appends, 1 to 1024; what a run appends beyond it is not drawn. Refused: a value that is returned, a function without `MaxVertexCount` or with one outside 1 to 1024, a parameter that is none of the three, the vertices or the stream passed with `ref` or `out`, an array without `[ArrayLength]` or with a length that names no primitive, two arrays or two streams or none, `[PrimitiveId]` twice or on another type, `[PrimitiveId]` or `[ArrayLength]` on a parameter of another function, a second geometry function in a class, a geometry function in a shader without a vertex function or with a compute function, and a method that is two stages. An override of a geometry function may leave the attributes to the method it overrides. `CS2X1056`. Where the shader is written (`CS2X8001`, `CS2X9001`): the array is one of the struct the vertex function returns, each value the pixel function reads is one the geometry function appends, with the same type, and one run writes 1024 numbers at most (the vertices times the numbers of one). Geometry functions are of HLSL 4.0 and later (`CS2X1054`). **The Metal Shading Language has none**: the Metal core library has neither the attribute nor the streams, so a shader that names them does not compile for Metal, and a source for all three languages has them inside `#if !CS2X_METAL`.

**A shader tessellates with a hull function (`[Hull]`), a patch constant function (`[PatchConstant]`) and a domain function (`[Domain]`), all three together** (`DOCS.md`, "Hull and domain functions"). They run between the vertex function and the pixel function of their shader, on patches, each a number of control points:

- **The hull function returns one control point of the patch**, a struct marked `[VertexOutPixelIn]`, and says how the patch is tessellated: `[Hull(Partitioning = ..., OutputTopology = ..., OutputControlPoints = n)]`, all three, with `n` from 1 to 32. It reads the control points as the vertex function returned them: an array, passed by value, of the struct the vertex function returns, with `[ArrayLength(n)]`, `n` from 1 to 32, which says how many a patch has. Optionally a `uint` marked `[OutputControlPointId]` (which control point the run returns) and one marked `[PrimitiveId]` (the number of the patch).
- **The patch constant function returns what is one for the whole patch**, a struct marked `[PatchConstant]`. It may read the same array of control points and `[PrimitiveId]`.
- **A struct marked `[PatchConstant]` has the tessellation factors and fields with a semantic of their own.** One field is marked `[TessFactor]`: an array of `float` with `[ArrayLength(3)]` for a triangle, 4 for a quad and 2 for an isoline. One at most is marked `[InsideTessFactor]`: a `float` for a triangle, an array of `float` with `[ArrayLength(2)]` for a quad. Every other field is a number or a vector with one semantic that is no other field's and is not `[Position]`, `[Target]` or `[Depth]`. The struct is not also marked `[VertexIn]`, `[VertexOutPixelIn]` or `[PixelOut]`. `CS2X1057`.
- **The domain function returns the vertex**, a struct marked `[VertexOutPixelIn]`, and says the shape of the patch: `[Domain(PatchDomain.Triangle)]`, `Quad` or `Isoline`. Its parameters, each optional: where in the patch the vertex is, marked `[DomainLocation]` (a `Float3` in a triangle, a `Float2` in a quad and an isoline), the control points as the hull function returned them (an array with `[ArrayLength]` of the struct it returns), the struct the patch constant function returned, and `[PrimitiveId]`.

Refused: a function that returns something else, a hull function without one of its three settings or with a number of control points outside 1 to 32, a domain function without its shape, a parameter that is none of those of its function, one of them twice, passed with `ref` or `out` or of another type, an array without `[ArrayLength]`, `[OutputControlPointId]` and `[DomainLocation]` on a parameter of another function, a second function of a kind in a class, a shader with one or two of the three, without a vertex function or with a compute function, and a method that is two stages. An override may leave the attributes to the method it overrides. `CS2X1056`. Where the shader is written (`CS2X8001`, `CS2X9001`): the hull and the patch constant function read the same patch, of the struct the vertex function returns; the domain function reads the control points the hull function returns, as many as it says, and the struct the patch constant function returns; that struct has the factors of the shape the domain function names; `OutputTopology.Line` is for an isoline and `TriangleCW` and `TriangleCCW` are for a triangle and a quad (`Point` for all three); a geometry function behind the domain function reads the primitive the patch is tessellated into; and each value the pixel function reads is one the domain function returns, with the same type. Hull and domain functions are of HLSL 5.0 and later (`CS2X1054`). **The Metal Shading Language has the domain function alone** ("Metal shaders").

**A shader may make its vertices itself, with a mesh function (`[Mesh(x, y, z)]`) and optionally an amplification function in front of it (`[Amplification(x, y, z)]`)** (`DOCS.md`, "Mesh and amplification functions"). Both run in groups of threads, as a compute function does, and the three numbers of each attribute are the threads of a group in each direction, 128 at most together. Both return nothing:

- **The mesh function writes the vertices and the primitives of one small mesh into arrays it is given**, each passed by value with `[ArrayLength(n)]`, `n` from 1 to 256, which is the most a group writes: one array of a struct marked `[VertexOutPixelIn]` (the vertices), one of `UInt3` (triangles) or of `UInt2` (lines), and optionally one of a struct marked `[PerPrimitive]`, as long as the primitives (what is one for a whole primitive). An array is only written, one whole element at a time, as a statement of its own (`vertices[i] = vertex;`): nothing is read from it, no part of an element is set alone, it is the value of nothing, and it is handed to no other function. Its other parameters, each optional: what the amplification function hands on, a struct passed with `in`, and the four numbers a thread is told (`[DispatchThreadId]`, `[GroupThreadId]`, `[GroupId]`, `[GroupIndex]`, as in a compute function).
- **A mesh function calls `SetMeshOutputCounts(vertices, primitives)` exactly once, as a statement of its own body**: not inside an `if`, a loop or another statement, and not in a function it calls. It says how many vertices and primitives the group writes.
- **The amplification function says how many groups of the mesh function run and hands them one struct.** Its parameters, each optional: a struct passed with `ref`, which every thread of its group writes into and the mesh function reads with `in`, and the four numbers a thread is told. **It calls `DispatchMesh(x, y, z)` exactly once, as the last statement of its own body.**
- **What is handed on is a struct of numbers, vectors, matrices, and arrays and structs of those**, the same struct in both functions, and neither function hands it, or a part of it, to another function with `ref`, `out` or `in`.
- **A struct marked `[PerPrimitive]` has fields with a semantic of their own.** Each is a number or a vector with one semantic that is no other field's and is not `[Position]`, `[Target]`, `[Depth]` or a value of the graphics API (`SV_...`). The struct is not also marked `[VertexIn]`, `[VertexOutPixelIn]` or `[PixelOut]`. `CS2X1057`. The pixel function reads one struct marked `[VertexOutPixelIn]`, and a field of it whose semantic is one of the primitive is the value of the primitive.

Refused: a function that returns a value, a group without threads or of more than 128, a parameter that is none of those of its function, one of them twice, of another type or passed another way, an array without `[ArrayLength]` or with a length outside 1 to 256, a mesh function without its vertices or its primitives, primitives and what is one for them of different lengths, a use of an array that is no write of a whole element, `SetMeshOutputCounts` or `DispatchMesh` anywhere but in its function, more than once, not at all, or in another place of it than said above, an array of what a mesh function writes as a parameter of another function, a second function of a kind in a class, an amplification function without a mesh function, a mesh function in a shader with a vertex, a hull, a domain, a geometry or a compute function, and a method that is two stages. An override may leave the attributes to the method it overrides. `CS2X1056`. Where the shader is written (`CS2X8001`, `CS2X9001`, `CS2X9501`): a vertex has a position; no value is written for a vertex and for a primitive both; a mesh function that is handed a struct has an amplification function that hands on the same one; what is handed on is 16,384 bytes at most; and each value the pixel function reads is one the mesh function writes, for a vertex or for a primitive, with the same type. Mesh and amplification functions are of HLSL 6.5 and later (`CS2X1054`).

**A function of a shader may trace a ray itself, with a ray query** (`RayQuery`, `RaytracingAccelerationStructure`, `RayDesc`, `RayFlags`; `DOCS.md`, "Ray queries"). It is no stage: a function of any stage traces. The types and their members are those of HLSL, and only what HLSL, GLSL and the Metal Shading Language all have is there:

- **The scene the rays are traced in is a field of a shader and nothing else** (`RaytracingAccelerationStructure`, with `[Slot(n)]` for its slot): what a program gives the shader, as a texture is. Refused: one as a field of a struct, a static field, a parameter, a return value or a local (`CS2X1058`), and an array of them (`CS2X1055`). A shader may have several.
- **A ray query is a local of a function and nothing else.** It is declared without a value, or with `new RayQuery()` or `default`, which is the same: `TraceRayInline` starts it. Refused: one as a field, a parameter (also with `ref`, `out` or `in`) or a return value (`CS2X1058`), an array of them (`CS2X1055`), and a query that is given the value of another, where it is declared or later (`CS2X1052`). A function may have several, and two may be traced side by side.
- **`TraceRayInline(scene, flags, mask, ray)` is given a scene of the shader by its name.** `Proceed()` answers true where the function has to decide on what the ray met, a triangle that is not opaque or a box of the program (`CommitNonOpaqueTriangleHit`, `CommitProceduralPrimitiveHit`), and false when the ray is done; what the query then says of the hit are its `Committed` members.
- **Of `RayFlags.ForceOpaque`, `ForceNonOpaque`, `CullOpaque` and `CullNonOpaque` a ray has one at most.** Direct3D and Vulkan do not allow two of them together, and what a ray with two finds is undefined: it differs between devices. Nothing checks it. Only the low eight bits of the mask count.
- **A member of a query says something only where there is what it is about**: a `Candidate` member after a `Proceed()` that answered true, a `Committed` member where `CommittedStatus()` is not `Nothing`, and a member of a triangle (`...TriangleBarycentrics`, `...TriangleFrontFace`, `CandidateTriangleRayT`) for a triangle alone. Anywhere else its value is undefined, as in HLSL.

Ray queries are of HLSL 6.5 and later, of GLSL 4.60 and of no GLSL ES, and of the Metal Shading Language 2.4 and later (`CS2X1054`), and a build has them only for a graphics API that traces rays (the sections of the targets, below).

**A shader may be a ray tracer by itself, with the six stages of ray tracing** (`[RayGeneration]`, `[Miss]`, `[ClosestHit("group")]`, `[AnyHit("group")]`, `[Intersection("group")]`, `[Callable]`; `DOCS.md`, "Ray tracing stages"). The HLSL and the GLSL target have them; the Metal target has none of the attributes and functions, so there the C# compiler refuses them. `CS2X1056`:

- **A function of a stage of ray tracing is a method of a shader that returns nothing**, not static and not generic, and the function of one stage. A shader may have several of a kind.
- **A ray generation and an intersection function take nothing.** A miss function takes what the ray carries: one struct marked `[RayPayload]`, passed with `ref`. A closest hit and an any hit function take that and then what is known of the hit, a struct passed with `in`: `BuiltInTriangleIntersectionAttributes`, or a struct of the program that the intersection function of the hit group reports. A callable function takes one struct of the program, passed with `ref`. A number, a vector or a type of the core library is no such struct.
- **The text of `[ClosestHit]`, `[AnyHit]` and `[Intersection]` is the name of a hit group**, which is not empty, and a hit group has one function of a kind at most.
- **The stages of ray tracing are a pipeline by themselves**: a shader with one has a ray generation function and no function of another stage (`[Vertex]`, `[Pixel]`, `[Compute]` and the others).
- **`TraceRay` is given a ray that carries a struct marked `[RayPayload]`, `CallShader` a struct of the program, and `ReportHit` a struct of the program for what is known of the hit.**
- **`IgnoreHit()` and `AcceptHitAndEndSearch()` are called in an any hit function itself**, which they end, and in no other method.

What only the build sees is an error of the emitter (`CS2X8001` for HLSL, `CS2X9001` for GLSL), since a function is written once for every stage that runs it:

- **Each function of the stages is called by the stages HLSL names for it, in the function of the stage or in a function it calls**: `TraceRay` by a ray generation, a closest hit and a miss function; `CallShader` by those and a callable function; `ReportHit` by an intersection function; `DispatchRaysIndex` and `DispatchRaysDimensions` by all six; `WorldRayOrigin`, `WorldRayDirection`, `RayTMin`, `RayTCurrent` and `IncomingRayFlags` by an intersection, an any hit, a closest hit and a miss function; `InstanceIndex`, `InstanceID`, `GeometryIndex`, `PrimitiveIndex`, `ObjectRayOrigin`, `ObjectRayDirection`, `ObjectToWorld3x4` and `WorldToObject3x4` by an intersection, an any hit and a closest hit function; `HitKind` by an any hit and a closest hit function. None of them is called in a shader without a ray generation function.
- **The scene of `TraceRay` is a field of the shader, named as it is.**
- **A closest hit and an any hit function of a hit group with an intersection function take the struct that function reports** (every `ReportHit` of it reports one struct), and those of a group without one take `BuiltInTriangleIntersectionAttributes`. What is known of a hit is 32 bytes at most, which is what Direct3D 12 takes and Vulkan promises.
- **What a ray carries, what a callable function is given and what is known of a hit are made of numbers, vectors, matrices, and arrays and structs of those.**

Nothing checks what only a program knows: that the functions a ray names by its numbers are where the program put them in its tables, that they take the struct the ray carries, that rays do not nest deeper than the program allowed, and that the number of `ReportHit` is below 128. Of the opacity flags a ray has one at most, as a ray query. `RayFlags.SkipClosestHitShader` is a flag of these rays alone, which a ray query ignores. `GeometryIndex` is of HLSL 6.5 and later.

The stages of ray tracing are of HLSL 6.3 and later and of GLSL 4.60 and of no GLSL ES (`CS2X1054`), and a build has them only for Direct3D 12 and for Vulkan 1.2 and later, with the extension of the API (the sections of the targets, below).

**A shader may be a work graph, whose functions are nodes that send each other records** (`[Node(NodeLaunch.Broadcasting | Coalescing | Thread, ...)]`; `DOCS.md`, "Work graphs"). Only the HLSL target has it: the types and attributes are in its core library alone, so the C# compiler refuses them for GLSL and for Metal. `CS2X1056`:

- **A node is a method of a shader that returns nothing**, not static and not generic, and the function of no other stage. A shader may have any number of nodes, and a shader with a node has no function of another stage.
- **A broadcasting and a coalescing node say the threads of a group** behind the launch (1 to 1024, 1 to 1024 and 1 to 64, and 1024 together), and a thread node says none. **A broadcasting node says its dispatch grid**, with `[NodeDispatchGrid(x, y, z)]` or with `[NodeMaxDispatchGrid(x, y, z)]` and not both (1 to 65,535 groups in a direction, 16,777,216 together), and no other node has one. `MaxRecursionDepth` is 0 or more.
- **The parameters of a node are, in this order and by value**: what it is sent (at most one: a `DispatchNodeInputRecord<T>` for a broadcasting node, a `ThreadNodeInputRecord<T>` for a thread node, a `GroupNodeInputRecords<T>` or an `EmptyNodeInput` for a coalescing node), the nodes it sends records to (`NodeOutput<T>`, `EmptyNodeOutput`, each with `[MaxRecords(n)]`, n from 1 on, and a `[NodeId]` that is not empty where it has one), and the numbers of its thread (`[DispatchThreadId]`, `[GroupThreadId]`, `[GroupId]`, a `UInt3` each, and `[GroupIndex]`, a `uint`; each once; none for a thread node, and for a coalescing node `[GroupThreadId]` and `[GroupIndex]` alone). Nothing else is a parameter of a node.
- **A record is a struct of the program**; a number, a vector or a type of the core library is none. `[MaxRecords]` on what a node is sent is for a coalescing node, 1 to 256. A node with `[NodeMaxDispatchGrid]` is sent a record with a field marked `[DispatchGrid]`.
- **`[NodeDispatchGrid]` and `[NodeMaxDispatchGrid]` are for a node, and `[MaxRecords]` and `[NodeId]` for a parameter of a node.**

`CS2X1058`: what a node is sent and a node it sends to (`DispatchNodeInputRecord`, `ThreadNodeInputRecord`, `GroupNodeInputRecords`, `EmptyNodeInput`, `NodeOutput`, `EmptyNodeOutput`) are parameters of a node and nothing else, and the records a node sends (`ThreadNodeOutputRecords`, `GroupNodeOutputRecords`) are a local and nothing else: no field, no parameter of another method, no return value. `CS2X1052`: such a local is declared with what `GetThreadNodeOutputRecords` or `GetGroupNodeOutputRecords` of an output returns, and is given no other value later.

What only the build sees is an error of the emitter (`CS2X8001`): the node a parameter sends to (the name of the parameter, or the text of its `[NodeId]`) is a node of the shader; that node is sent the struct the parameter sends, and records without values go to a node that is sent nothing or takes an `EmptyNodeInput`; a node that sends to itself says `MaxRecursionDepth`, and a node that says it sends to itself; a record has one field marked `[DispatchGrid]` at most, a `UInt3`, a `UInt2` or a `uint`; and `GetRemainingRecursionLevels` is for a shader of nodes.

Nothing checks what Direct3D 12 checks when the graph runs: that a node sends no more records than its `[MaxRecords]` says, that it calls `OutputComplete` for the records it asked for, and that the grid a record says is within `[NodeMaxDispatchGrid]`. A record is read and written whole.

Work graphs are of HLSL 6.8 and later (`CS2X1054`), and a build has them only for Direct3D 12, with the extension of the API (the section of the target, below).

**A shader has constants, textures, samplers and functions, and nothing else.** Refused: a constructor of a shader with code, a static constructor, a field of a shader that the shader writes (an element of a `RWStructuredBuffer` and a texel of a texture that is written are no such write), a texture or a sampler that is not a field of a shader, a value of a field that is not made of numbers, an array of constant buffers, a struct that holds itself through an array, `new` of the array of a struct with another length or with values, and the shader itself (`this`) as a value. `CS2X1058`.

**A buffer of elements and a texture a shader writes are fields of a shader and nothing else** (`StructuredBuffer<T>`, `RWStructuredBuffer<T>`, `RWTexture2D<T>`, `RWTexture3D<T>`, `RWTexture2DArray<T>`; `DOCS.md`, "Buffers of elements and textures a shader writes"). Refused: one as a field of a struct, a parameter, a return value or a local, and `[Format]` on anything but a texture that is written, or with a format that does not hold what a texel of the texture is (`CS2X1058`); an array of them, an element that is a texture or a sampler, and a texel that is not `Float4`, `Int4`, `UInt4`, `float`, `int` or `uint` (`CS2X1055`). An element and a texel are read and written whole, by the indexer of the type. The types are of HLSL 5.0 and later (`CS2X1054`).

### What a shader does differently (HLSL target)

A shader is HLSL, and it computes what HLSL computes. Nothing is added to make it compute what .NET would.

- `a && b`, `a || b` and `c ? a : b` are the operators of HLSL. fxc evaluates both sides whatever the first one is, so a call on the right-hand side is made every time.
- Numbers are those of HLSL and of the graphics hardware: a `float` may be computed less precisely than IEEE 754 asks, an integer division by zero and an overflow give what the hardware gives, and a `float` to `int` conversion out of range is not defined.
- Before HLSL 4.0 graphics hardware has no integers: an `int` is computed as a float, so it is exact up to 2^24 only, and `/` and `%` of two `int` are what the compiler of HLSL makes of them with floats.
- A static field of a static class is a global of the stage that is set again for every vertex and every pixel: nothing is kept from one run of a function to the next, and the vertex function and the pixel function do not share it.
- A field of a shader has the value it was declared with only when the program that draws sets it: Direct3D does not apply the default of a constant by itself. The metadata has the value for that.
- **A shader is built for one graphics API in one version** (`--target d3d-11`; `DOCS.md`, "Graphics APIs"), and its file says which (`Metadata.Api`, `ApiMajor`, `ApiMinor`). It runs on that version of the API and on a later one that takes the same version of HLSL: a shader of HLSL 4.0 built for Direct3D 10 is the same program Direct3D 11 takes, and a shader of HLSL 3.0 is one for Direct3D 9 alone. Nothing in the compiled program differs with the version of Direct3D; the version decides which versions of HLSL the build accepts.
- **A shader for Direct3D 8 (`--target d3d-8`, `d3d-8.1`) needs its vertex declaration from the program that loads it**, with what the file of the shader says: the input register of each element of the vertex stream (`Location`) and the numbers the vertex program reads from constant registers without setting them (`ShaderStageInfo.Literals`). Direct3D 9 and later need neither, because there the vertex program says both itself. A shader for Direct3D 8 that is drawn without its literals computes with whatever those registers hold, and nothing reports it. The vertex program of such a shader is not one Direct3D 9 creates (it has no `dcl` instructions), and the one of a shader for Direct3D 9 is not one Direct3D 8 creates. No shader was created on a Direct3D 8 device so far (`DOCS.md`, "Graphics APIs").
- **An element of a buffer of elements lies as Direct3D packs it**, which is not how a constant buffer lies: every value starts at a multiple of the size of its numbers and takes those numbers and nothing else. The metadata has each offset and how far the elements are apart.
- **A compute function is a program of its own** (`cs_5_0` and later), which Direct3D 11 and 12 run with `Dispatch`: the groups a program asks for, each of the threads the attribute says. What it reads and writes has the registers of every function (`b`, `t`, `s`, `u`), and what it writes has the slots Direct3D has for it to itself, since it returns no colors: 8 in Direct3D 11, 64 in Direct3D 12.
- **A geometry function is a program of its own** (`gs_4_0` and later), which Direct3D 10 and later run between the two others. The function has `[maxvertexcount(n)]`, the word of the primitive in front of the array of its vertices (`point`, `line`, `triangle`, `lineadj`, `triangleadj`) and the stream as an `inout` parameter. A shader with one has three programs in its file, and the stage says the primitive it reads, what it writes and the most vertices of a run (`InputPrimitive`, `OutputPrimitive`, `MaxVertices`). A program draws with the primitives the function reads: Direct3D refuses another topology. One run writes 1024 numbers at most, which is what Direct3D takes (`CS2X8001`).
- **A hull function and a domain function are programs of their own** (`hs_5_0`, `ds_5_0` and later), which Direct3D 11 and 12 run between the vertex program and the geometry or the pixel program. The patch constant function is part of the hull program. A shader that tessellates has four programs in its file (five with a geometry function), and a program draws patches of as many control points as the hull stage says (`InputControlPoints`): Direct3D refuses another topology. The domain function of the HLSL always declares the control points and the tessellation factors, also where the C# function takes neither. `Partitioning.Pow2` is of Direct3D alone.
- **A mesh function and an amplification function are programs of their own** (`ms_6_5`, `as_6_5` and later), which Direct3D 12 runs in place of the vertex program and what follows it, on a device with mesh shaders alone. So a build for Direct3D 12 has them only when the command line names the feature (`--target-extension d3d-mesh-shader`; `CS2X8001` without it, and for every Direct3D before 12), and a program asks the device for it (`MeshShaderTier`). The mesh function has `[numthreads]` and `[outputtopology("triangle")]` or `"line"`, and its arrays are `out vertices`, `out indices` and `out primitives` parameters; what the amplification function hands on is a `groupshared` global of the HLSL, the fourth argument of its `DispatchMesh`, and an `in payload` parameter of the mesh function. A program draws with `DispatchMesh` of the command list and gives no vertices.
- **The stages of ray tracing are one library** (`lib_6_3` and later), which dxc compiles once: each function of a stage has `[shader("raygeneration")]`, `"miss"`, `"closesthit"`, `"anyhit"`, `"intersection"` or `"callable"` in front of it, every other function is `static`, and the file of the shader has one program that every stage names, each with the name of its function. They are for Direct3D 12 alone, and only when the command line names the feature (`--target-extension d3d-ray-tracing`; `CS2X8001` without it, and for every Direct3D before 12): a device runs them only where it has DirectX Raytracing (`RaytracingTier`), which a program asks the device. The registers are one set for all the functions (the global root signature of the program); no function has resources of its own. From HLSL 6.7 on dxc is told not to ask for the qualifiers of what a ray carries (`-disable-payload-qualifiers`), which CS2X does not write.
- **The nodes of a work graph are one library** (`lib_6_8` and later), which dxc compiles once: each node has `[shader("node")]` in front of it with its launch (`[NodeLaunch("broadcasting")]`, `"coalescing"`, `"thread"`), its grid, the threads of a group, `[NodeIsProgramEntry]` and `[NodeMaxRecursionDepth(n)]` where it says them, every other function is `static`, and the file of the shader has one program that every stage names, each with the name of its function, which is the name of the node in the graph. A parameter that sends records has `[NodeID("...")]` with the name of the function of the node it sends to. They are for Direct3D 12 alone, and only when the command line names the feature (`--target-extension d3d-work-graphs`; `CS2X8001` without it, and for every Direct3D before 12): a Direct3D 12 device runs a work graph only where it has the feature (`WorkGraphsTier` of `D3D12_FEATURE_D3D12_OPTIONS21`), which a program asks the device. The registers are one set for all the nodes.
- **A ray a function traces is for Direct3D 12 alone, and only when the command line names the feature** (`--target-extension d3d-ray-tracing`; `CS2X8001` without it, and for every Direct3D before 12): a Direct3D 12 device traces a ray in a function only where it has DirectX Raytracing 1.1 (`RaytracingTier` of `D3D12_FEATURE_D3D12_OPTIONS5`), which a program asks the device. The scene is a `RaytracingAccelerationStructure` at a `t` register, which the textures and the buffers that are read share, and a query is a `RayQuery<RAY_FLAG_NONE>`: it has no flags of its own.
- **`OutputTopology.TriangleCW` is triangles that turn as the control points of the patch do**, where the domain function places a vertex by its weights (`DOCS.md`, "Hull and domain functions"), and `TriangleCCW` triangles that turn the other way. That is what the words of HLSL mean (`triangle_cw`, `triangle_ccw`), and CS2X writes for every other graphics API the word that turns the triangles the same way.
- **What a shader writes beside its colors is held to what Direct3D of the build has** (`CS2X8001`). For Direct3D 11 a vertex function, a hull function, a domain function and a geometry function write nothing, and what a pixel function writes has the slots 0 to 7 together with its colors, which have the first ones; Direct3D 12 has neither limit. A texel of a texture that is written is read only where it is one number of 32 bits (`RWTexture2D<float>`, `<int>`, `<uint>`), in every version: any other format is read on a device with a feature for it alone.
- **A shader of Direct3D 9 whose stages have different versions is two programs like any other**: `CreateVertexShader` takes the vertex program and `CreatePixelShader` the pixel program, each of its own version (the file has the version of each stage). Direct3D 9 runs a vertex shader of 3.0 with a pixel shader of any version before it; a pixel shader of 3.0 runs with a vertex shader of 3.0 alone, which the build refuses otherwise.

### Shaders for Vulkan (HLSL target)

A shader of HLSL 6.0 or later is built for Vulkan as it is for Direct3D, from the same HLSL: dxc writes each stage as a SPIR-V module in place of the program Direct3D takes. What the program that draws goes by is different, and the metadata of the shader has it.

- **A buffer, a texture and a sampler are bound by a descriptor set and a binding.** Direct3D counts each kind by itself, so `b2`, `t2` and `s2` are three things; Vulkan has one number for one thing. Each gets a binding of its own in set 0, counted from 0 without a gap: the buffer of the loose constants first, where the shader has loose constants, then the constant buffers in the order of their slots, then the textures in the order of theirs, then the samplers. The slots stay in the metadata beside the bindings. A texture and a sampler are two bindings, a sampled image and a sampler, as they are two things in the shader.
- **A value a stage reads or writes has a location.** Direct3D hands a value over by its semantic, Vulkan by a number. The values of a struct take the locations from 0 on in the order of the struct, one each (a matrix one for each row). A color the pixel function writes is at the location of its number (`[Target(1)]`: 1). A value Vulkan keeps itself (the position the vertex function returns, the depth the pixel function writes) has none. The vertex stream a program describes to Vulkan goes by these locations.
- **The pixel function reads each value where the vertex function wrote it.** With one `[VertexOutPixelIn]` struct for both that is always so. With two, each value the pixel function reads has to be at the same place in both structs with the same type; a shader where it is not would draw with one value in the place of another, so it is refused for Vulkan (`CS2X8001`). Direct3D takes it. The pixel function may read fewer values than the vertex function returns.
- **The constants of a buffer lie where every device of Vulkan takes them** (the layout `std140` of OpenGL), not where Direct3D has them. A scalar starts at a multiple of its size, a vector of two at a multiple of two scalars, a vector of three or four at a multiple of four. A matrix is kept by columns as for Direct3D, each at a multiple of 16 bytes, and its last column is filled up to 16 as well. Every element of an array starts at a multiple of 16 bytes and is filled up to the next. A struct starts at a multiple of 16 bytes and is filled up to the next. So nothing is packed into what is left behind a struct, an array or a matrix, where Direct3D puts the next value if it fits, and a vector does not start in the middle of four numbers. `float A; Float3 B;` is 0 and 4 for Direct3D and 0 and 16 for Vulkan. A program that fills a buffer goes by the offsets of the metadata, which are those of the API the shader was built for.
- **Nothing is turned around.** The position a vertex function returns is handed to Vulkan as it is, and Vulkan has y pointing down where Direct3D has it pointing up (depth is 0 to 1 in both). A program that draws with both turns its viewport around for Vulkan (a negative height) or its projection.
- **A `double`, and a `long` or `ulong`, need a device that has them.** The module of a stage that uses one says so (the capabilities `Float64` and `Int64`), and a device takes it only with the features `shaderFloat64` and `shaderInt64`.
- **The SPIR-V is written for the version of Vulkan the build names** (`--target vulkan-1.2`), and a device of that version or a later one takes it: SPIR-V 1.0 for Vulkan 1.0, 1.3 for Vulkan 1.1, 1.5 for Vulkan 1.2, 1.6 for Vulkan 1.3 and 1.4. A device of an older Vulkan may refuse the module. dxc writes modules for Vulkan up to 1.3, so a shader of HLSL is not built for Vulkan 1.4 (the build is an error); glslc writes one for Vulkan 1.4, and a Vulkan 1.4 device takes the module of a shader of HLSL built for Vulkan 1.3. The same holds for the GLSL target.
- **`Sign` of a `long` does not compile.** dxc 1.10, the one of the Vulkan SDK 1.4.370, writes SPIR-V for it that it then refuses itself (`GLSL.std.450 SSign`), and the build ends with what dxc said. Direct3D has it.
- **The position a pixel function reads has 1/w as its fourth number.** `[Position]` in what a pixel function reads is the place of the pixel (x, y, depth). Direct3D gives w as the fourth number, Vulkan one divided by w.
- **A buffer of elements has a binding behind the samplers, and its elements the layout `std430`**: the buffers that are read first, in the order of their slots, then those that are written, then the textures that are written. An element lies by the rules of the constant buffers, but an array and a struct are not filled up to a multiple of 16 bytes.
- **A geometry function is built for Vulkan only when the command line names the feature** (`--target-extension vulkan-geometry`; `CS2X8001` without it): a Vulkan device runs one only where it has the feature `geometryShader`, and a program has to ask the device for it. One run is held to what Vulkan promises every device with the feature: 256 vertices (`maxGeometryOutputVertices`) and 1024 numbers (`maxGeometryTotalOutputComponents`). More works on a device with higher limits alone, and no extension of CS2X names those yet. Direct3D 10 and later run a geometry function always.
- **A hull and a domain function are built for Vulkan only when the command line names the feature** (`--target-extension vulkan-tessellation`; `CS2X8001` without it): a Vulkan device runs them only where it has the feature `tessellationShader`, and a program has to ask the device for it. `Partitioning.Pow2` is refused, since Vulkan has no such division (`CS2X8001`). The triangles turn as for Direct3D with the origin of the domain a pipeline has by itself (the upper left one). Direct3D 11 and 12 tessellate always.
- **A mesh and an amplification function are built for Vulkan 1.2 and later, and only when the command line names the extension** (`--target-extension vulkan-mesh-shader`; `CS2X8001` without it, and for Vulkan 1.0 and 1.1): a Vulkan device runs them only where it has the extension `VK_EXT_mesh_shader` with its features `meshShader` and `taskShader`, which a program turns on when it makes the device. The HLSL of such a build differs from the one for Direct3D in a shader with a `[PerPrimitive]` struct alone: the values of a primitive in what the pixel function reads are marked `[[vk::ext_decorate(5271)]]` (`PerPrimitiveEXT`), and the pixel function `[[vk::ext_extension("SPV_EXT_mesh_shader")]]` and `[[vk::ext_capability(5283)]]`, since dxc has no word of HLSL for them and Vulkan refuses the module of the pixel stage without them. A mesh and an amplification function may write a buffer of elements and a texture: the feature Vulkan asks for where a vertex function writes is not for these stages.
- **The stages of ray tracing are built for Vulkan 1.2 and later, and only when the command line names the extension** (`--target-extension vulkan-ray-tracing`; `CS2X8001` without it, and for Vulkan 1.0 and 1.1): a Vulkan device runs them only where it has the extensions `VK_KHR_ray_tracing_pipeline` and `VK_KHR_acceleration_structure`. The HLSL is the one for Direct3D, and dxc writes one SPIR-V module with an entry point for each function. **Where a function names a scene, the build needs `--target-extension vulkan-ray-query` too**: dxc names ray queries (the capability `RayQueryKHR`) in every such module, although the shader has no query, so a device takes the module only where it also has `VK_KHR_ray_query`. CS2X changes nothing in what dxc writes.
- **A work graph is not built for Vulkan** (`CS2X8001`): Vulkan has no work graphs, and what dxc writes of a node as SPIR-V is an experiment CS2X does not build.
- **A ray a function traces is built for Vulkan 1.2 and later, and only when the command line names the extension** (`--target-extension vulkan-ray-query`; `CS2X8001` without it, and for Vulkan 1.0 and 1.1): a Vulkan device traces one only where it has the extensions `VK_KHR_ray_query` and `VK_KHR_acceleration_structure`, which a program turns on when it makes the device. The extension asks for SPIR-V 1.4 or later, which dxc writes for Vulkan 1.2 and later; dxc itself compiles a query for Vulkan 1.0, so CS2X refuses it. The HLSL is the one for Direct3D. The scene has a binding of its own in set 0, behind every other binding of the shader, so a shader without one keeps the bindings it had.
- **A vertex function, a hull function, a domain function, a geometry function and a pixel function read buffers and write nothing** (`CS2X8001`). Vulkan lets them write a buffer or a texture only on a device with a feature for it (`vertexPipelineStoresAndAtomics`, `fragmentStoresAndAtomics`), so a function that does is built only when the command line names the feature: `--target-extension vulkan-vertex-stores` for a vertex, a hull, a domain and a geometry function, `--target-extension vulkan-fragment-stores` for a pixel function.
- **A compute function is held to what Vulkan promises every device** (`CS2X8001`): a group of 128 threads at most (`maxComputeWorkGroupInvocations`; Direct3D takes 1024), and in one function, of any stage, four buffers of elements and four textures that are written (`maxPerStageDescriptorStorageBuffers`, `maxPerStageDescriptorStorageImages`). More works on a device with higher limits alone, and no extension of CS2X names those yet.
- **A texture that is written has the format the shader names.** A texel of `Rgba8Unorm` or `Rgba8Snorm` is `unorm float4` or `snorm float4` in the HLSL, for both APIs, and for Vulkan the texture also says its format where it is not the one dxc takes from the type of a texel (`Rgba32Float`, `R32Float`, `R32Int`, `R32UInt`).
- As for Direct3D, a field has the value it was declared with only when the program sets it: the metadata has the value.

## GLSL shaders

A shader project that is written as GLSL is the same C#, and every rule of "HLSL shaders" holds for it under the same number. How a shader is written as GLSL is in `DOCS.md` ("The GLSL target", "GLSL versions"). What a version of GLSL has is different:

- **No version has `long` and `ulong`.** `CS2X1055`.
- **`double` is a type of GLSL from 4.00 on, and no type of GLSL ES.** `CS2X1054`.
- **`CountBits`, `FirstBitHigh`, `FirstBitLow` and `ReverseBits` are functions of GLSL from 4.00 on and of GLSL ES from 3.10 on.** `CS2X1054`.
- **A buffer of elements is of GLSL from 4.30 on and of GLSL ES from 3.10 on; a texture that is written of GLSL from 4.20 on and of GLSL ES from 3.10 on.** `CS2X1054`.
- **A compute function is of GLSL from 4.30 on and of GLSL ES from 3.10 on.** `CS2X1054`.
- **A geometry function is of GLSL from 1.50 on and of GLSL ES from 3.20 on** (`CS2X1054`). GLSL ES 3.10 has one by an extension of GLSL (`GL_EXT_geometry_shader`), which a build writes only when the command line names it (`--target-extension gles-geometry`; `CS2X9001` without it).
- **A hull and a domain function are of GLSL from 4.00 on and of GLSL ES from 3.20 on** (`CS2X1054`). GLSL ES 3.10 has them by an extension of GLSL (`GL_EXT_tessellation_shader`), which a build writes only when the command line names it (`--target-extension gles-tessellation`; `CS2X9001` without it).
- **A mesh and an amplification function are of GLSL 4.50 and 4.60, for Vulkan alone, and of no GLSL ES** (`CS2X1054` for the version, `CS2X9001` for a build for OpenGL or OpenGL ES). GLSL has them by the extension `GL_EXT_mesh_shader`, which is of Vulkan, and a build writes it only when the command line names the feature (`--target-extension vulkan-mesh-shader`).
- **The stages of ray tracing are of GLSL 4.60, for Vulkan alone, and of no GLSL ES** (`CS2X1054` for the version, `CS2X9001` for a build for OpenGL or OpenGL ES). GLSL has them by the extension `GL_EXT_ray_tracing`, which is of Vulkan, and a build writes them only when the command line names the feature (`--target-extension vulkan-ray-tracing`).
- **The GLSL target has no work graphs**: its core library has none of the types and attributes, so a shader that names one is refused by the C# compiler (CS0246).
- **A ray a function traces is of GLSL 4.60, for Vulkan alone, and of no GLSL ES** (`CS2X1054` for the version, `CS2X9001` for a build for OpenGL or OpenGL ES, which trace no rays). GLSL has it by the extension `GL_EXT_ray_query`, which is of Vulkan, and a build writes it only when the command line names the feature (`--target-extension vulkan-ray-query`).
- Everything else a shader may use is in every version from GLSL 3.30 and GLSL ES 3.00 on: `uint` and its vectors, the operators of bits, `switch`, `Texture2DArray`, `Load` of a texture, constant buffers, and writing an element of an array at an index that is computed when the shader runs.

The versions before them lack more, each by its specification. All of it is `CS2X1054`, or `CS2X9001` where only the emitter sees it. Some of it an extension of GLSL gives an old version, and a build has that only when the command line names the extension (`--target-extension`; `DOCS.md`, "Target extensions"): the last column.

| What | GLSL from | GLSL ES from | Before, with |
|---|---|---|---|
| `uint` and its vectors; an integer a vertex function hands to a pixel function | 1.30 | 3.00 | |
| `&`, `\|`, `^`, `~`, `<<`, `>>` of integers | 1.30 | 3.00 | `opengl-gpu-shader4` (GLSL 1.10, 1.20) |
| `Texture2DArray` | 1.30 | 3.00 | |
| `SampleLevel` in what a pixel function runs, and `SampleGrad` (a vertex function reads a level in every version) | 1.30 | 3.00 | `opengl-texture-lod` (GLSL 1.10, 1.20); `gles-texture-lod` (GLSL ES 1.00: `Texture2D`, `TextureCube`) |
| `Load` of a texture | 1.30 | 3.00 | `opengl-gpu-shader4` (GLSL 1.10, 1.20) |
| `Round`, `Trunc`, `Sinh`, `Cosh`, `Tanh`, `Modf`, `IsNaN`, `IsInf`; `Abs`, `Sign`, `Min`, `Max`, `Clamp` of integers | 1.30 | 3.00 | |
| `SV_VertexID` | 1.30 | 3.00 | `opengl-gpu-shader4` (GLSL 1.10, 1.20) |
| `SV_InstanceID` | 1.40 | 3.00 | `opengl-gpu-shader4` (GLSL 1.10, 1.20) |
| Copying or returning a struct that has an array in it. Such a struct is a local or a parameter whose fields are set one by one, `default` and `new S()` included. | 1.20 | 3.00 | |
| Matrices that are not square (`Float3x4`); `Transpose` | 1.20 | 3.00 | |
| A matrix made of another matrix (`(Float3x3)world`) | 1.20 | 1.00 | |
| `Determinant` | 1.50 | 3.00 | |
| `AsFloat`, `AsInt` and `AsUInt` of a float; a constant that is not a number, or is one without an end (`0f / 0f`) | 3.30 | 3.00 | |
| `Texture3D` | 1.10 | 3.00 | `gles-texture-3d` (without `SampleGrad`, and `SampleLevel` in a vertex function only) |
| `Ddx`, `Ddy`, `Fwidth` | 1.10 | 3.00 | `gles-derivatives` |
| `SV_Depth` | 1.10 | 3.00 | `gles-frag-depth` |
| A second color of a pixel function | 1.10 | 3.00 | `gles-draw-buffers` |

- **A shader built with one of these extensions asks for it** (`#extension GL_OES_standard_derivatives : require` in each stage that uses it), so a driver without the extension refuses the shader when a program loads it, and no later. The names of what is written are those of the extension (`texture2DLodEXT`, `gl_FragDepthEXT`).
- **`double` and `long` are built for Direct3D and Vulkan only when the command line names the feature** (`--target-extension d3d-double`, `d3d-int64`, `vulkan-double`, `vulkan-int64`): a device computes with them only where it has the feature, and a shader with such a type is not created by a device without it. The shader itself is the same with the name; the program asks the device. OpenGL 4.0 and later compute with doubles always.

- **`switch` is a chain of tests before GLSL 1.30 and GLSL ES 3.00**, which have none, as it is for HLSL before 4.0.
- **`a & b` and `a | b` of two bools still compute both sides** where the integers have no bits: as a product and a sum of 0 and 1.
- **GLSL ES 1.00 has what every OpenGL ES 2.0 runs, and the rest only by extension.** Appendix A of its specification lets hardware refuse a `for` that does not count to a constant, `while` and `do`, and an index of an array, a vector or a matrix that is made of more than constants and counters of loops (a uniform takes any index in a vertex function). WebGL 1 refuses all of it; glslang and the driver of a desktop do not. A build for `glsl-es-1.00` refuses each of those as an error unless its extension is named (`--target-extension gles-dynamic-loop`, `gles-while-loop`, `gles-dynamic-index`; `DOCS.md`, "Target extensions"), and with the extension writes the shader as it is, for the hardware that takes it. What the appendix leaves open besides and CS2X does not check: how long a shader may be and how many variables it may have (hardware decides), how many varyings and uniforms fit (the driver reports it when the program is linked), and that a texture with mip levels read inside an `if` or a loop whose condition is no constant gives an undefined value.

### What a shader does differently (GLSL target)

A shader is GLSL, and it computes what GLSL computes. Nothing is added to make it compute what .NET would, and where the HLSL target and the GLSL target differ, that is here.

- **`a && b`, `a || b` and `c ? a : b` evaluate what C# evaluates**: GLSL leaves out the right-hand side where the left one decides, and the branch that is not taken. The compilers of HLSL evaluate both.
- **`a % b` has the sign of `a`, as in C#.** GLSL says nothing about `%` of a negative integer, and its `mod` of floats has the sign of `b`, so both are written out: `a - b * (a / b)` for `int` and its vectors, `a - b * trunc(a / b)` for floats (before GLSL 1.30 and GLSL ES 3.00, which have no `trunc`, with `sign` and `floor`). `%` of `uint` is the operator of GLSL.
- Numbers are those of GLSL and of the graphics hardware: a `float` may be computed less precisely than IEEE 754 asks, a division of integers by zero gives what the hardware gives, and a `float` to `int` conversion out of range is not defined. In GLSL ES every number is `highp`; in GLSL ES 1.00 it is `mediump` on hardware whose pixel stage has no `highp`, in both stages.
- **A matrix is kept by rows, as a program fills it for HLSL.** A matrix of C# is written as the matrix of GLSL with rows and columns exchanged, and every product the other way round, so a shader computes the same numbers, and a constant buffer has the same bytes as the HLSL target has for Vulkan.
- **The constants of a block lie by the layout `std140`**, as "Shaders for Vulkan (HLSL target)" says it: the offsets of the metadata are those of the HLSL target for Vulkan, not those of Direct3D.
- **A field has the value it was declared with only when the program sets it.** GLSL has no words for the value a member of a uniform block starts with, so it is in the metadata alone.
- A static field of a static class is a global of the stage that is set again for every vertex and every pixel, as in HLSL.
- **Nothing is turned around.** The position a vertex function returns is handed on as it is. OpenGL has y pointing up, as Direct3D has, and its depth from -1 to 1 where Direct3D and Vulkan have 0 to 1 (a program can ask OpenGL 4.5 for 0 to 1 with `glClipControl`); Vulkan has y pointing down. A program that draws with more than one of them turns its projection or its viewport around.
- **`[Position]` in what a pixel function reads is `gl_FragCoord`**: the fourth number is one divided by w, and for OpenGL y counts from the lower edge of the window, where Direct3D and Vulkan count from the upper edge.
- **Before GLSL 1.40 and GLSL ES 3.00 a constant is a uniform by its name, and the offsets of the metadata are no layout the hardware has.** They are where each constant lies in a block of bytes a program may keep them in, the same as in the other versions; the program sets each uniform from there (`DOCS.md`, "GLSL versions").
- **The derivatives are those of GLSL.** `Ddx`, `Ddy` and `Fwidth` are `dFdx`, `dFdy` and `fwidth`; for OpenGL, y of a derivative points the way y of the window points.

### Shaders for OpenGL and for Vulkan (GLSL target)

- **For OpenGL a texture has one sampler.** GLSL for OpenGL has no sampler apart from a texture (`sampler2D` is both), so a texture that a shader reads with two samplers is refused (`CS2X9001`), and a program binds the sampler of the metadata to the unit of the texture. A sampler that two textures are read with is listed for each. For Vulkan a texture and a sampler are apart, as in HLSL.
- **For OpenGL a buffer and a texture are bound by a slot**: the binding point of a uniform block, and the texture unit. Before GLSL 4.20 and GLSL ES 3.10 the source cannot say the slot, and a shader has every block at binding point 0 and every texture at unit 0 until the program sets them from the metadata.
- **For OpenGL a value goes from the vertex function to the pixel function by its name**, which is made of its semantic, so the pixel function may read another struct than the vertex function returns. For Vulkan it goes by its location, with the rule of "Shaders for Vulkan (HLSL target)".
- **For Vulkan the sets, bindings and locations are those the HLSL target gives the same shader**, so a program draws with a shader of either target the same way. `Load` of a texture needs no sampler there, which GLSL for Vulkan has as the extension `GL_EXT_samplerless_texture_functions` of glslang; it is the one extension a shader names, and only in a stage that calls `Load`.
- **Only the versions with the words for a binding are built for Vulkan**: GLSL from 4.20 on and GLSL ES from 3.10 on (`CS2X9002`).
- **A shader is built for OpenGL or for OpenGL ES in one version** (`--target opengl-3.3`, `--target gles-3.0`), and its file says which (`ShaderApi.OpenGL` or `ShaderApi.OpenGLES`, `ApiMajor`, `ApiMinor`). A shader of GLSL needs a context of OpenGL of that version or a later one that still takes its GLSL, in the core profile from OpenGL 3.2 on, which has GLSL 1.40 as its oldest; a shader of GLSL ES needs a context of OpenGL ES of that version or later. The GLSL itself does not differ with the version of the API: the version decides which versions of the language the build accepts, by what the specification of that OpenGL asks every driver to compile. A driver may compile more than its specification asks, and CS2X does not rely on it.
- **OpenGL promises buffers of elements and written textures to a pixel function, eight of each, and to no vertex function; OpenGL ES to neither** (`CS2X9001`). A shader for OpenGL that uses one in a vertex, a hull, a domain or a geometry function is built only with `--target-extension opengl-vertex-storage` (a device may have none there: `GL_MAX_VERTEX_SHADER_STORAGE_BLOCKS`, `GL_MAX_VERTEX_IMAGE_UNIFORMS` and those of the other stages may be 0), and then a shader has eight of a kind. One that uses more than eight of a kind or a slot beyond 7 is refused, and so is every shader for OpenGL ES that uses one in a vertex or a pixel function: there they are for compute functions alone. For Vulkan the rule is the one of the HLSL target: both functions read buffers, and write only with the extension of the feature (`vulkan-vertex-stores`, `vulkan-fragment-stores`). OpenGL ES has no extension for it.
- **A geometry function is a source of its own** (`<Class>.geom`), which says once what the stage reads and writes (`layout(triangles) in;`, `layout(triangle_strip, max_vertices = 6) out;`). GLSL has no stream: `Append(vertex)` is a call of a function of the stage (`cs2x_append`) that sets the variables the stage writes and calls `EmitVertex()`, and `RestartStrip()` is `EndPrimitive()`. The stage reads what the vertex stage wrote under the same names, as arrays (`io_TEXCOORD0[]`), and what it writes has names of its own (`go_TEXCOORD0`), which the pixel stage of such a shader reads. The number of the primitive is `gl_PrimitiveIDIn`.
- **A hull function and a domain function are sources of their own** (`<Class>.tesc`, `<Class>.tese`). The first has the hull and the patch constant function and says the control points a patch leaves it with (`layout(vertices = 3) out;`); its `main` runs the hull function for one control point (`gl_InvocationID`) and, in the run of control point 0, the patch constant function, whose factors are `gl_TessLevelOuter` and `gl_TessLevelInner` and whose other fields are `patch out` variables (`po_TEXCOORD3`). The second says the shape, the division and the turn (`layout(triangles, fractional_odd_spacing, ccw) in;`, with `point_mode` for points), and the location is `gl_TessCoord`. The hull stage reads what the vertex stage wrote as arrays (`io_COLOR0[]`) and writes the control points under names of its own (`ho_COLOR0[]`), and what the domain stage writes is `do_COLOR0`, which the pixel stage of such a shader reads. `Partitioning.Pow2` is refused: GLSL has no such division (`CS2X9001`).
- **The word for the turn of the triangles is the one of the graphics API**: for OpenGL and OpenGL ES `OutputTopology.TriangleCW` is written `ccw` and `TriangleCCW` `cw`, since `cw` of OpenGL is the turn Direct3D calls counterclockwise, and for Vulkan `TriangleCW` is `cw`. The triangles turn the same way on every API.
- **A hull and a domain function are built for Vulkan only with `--target-extension vulkan-tessellation`**, as for the HLSL target. A buffer of elements and a texture that is written are in them what they are in a vertex function: OpenGL and OpenGL ES promise them none, and Vulkan lets them read buffers and write nothing. The size of a point (`PSIZE`) in what a hull or a domain function reads or returns is for OpenGL alone: OpenGL ES has it there by an extension of its own (`GL_EXT_tessellation_point_size`) and Vulkan on a device with a feature (`shaderTessellationAndGeometryPointSize`), and no extension of CS2X names either yet (`CS2X9001`).
- **A mesh function and an amplification function are sources of their own** (`<Class>.mesh`, `<Class>.task`), for Vulkan 1.2 and later and with `--target-extension vulkan-mesh-shader` alone (`CS2X9001`), as for the HLSL target. Each asks for the extension (`#extension GL_EXT_mesh_shader : require`) and says the threads of a group (`layout(local_size_x = ...) in;`); the mesh stage says what it writes and the most of it (`layout(triangles, max_vertices = 64, max_primitives = 126) out;`, or `lines`). GLSL has no arrays to write to as HLSL has: an element is written by a function of the stage (`cs2x_set_vertex`, `cs2x_set_primitive`), which sets `gl_MeshVerticesEXT[i].gl_Position` and an array for each other value (`mo_COLOR0[]` for a vertex, `perprimitiveEXT ... mp_TEXCOORD3[]` for a primitive, which the pixel stage of such a shader reads under the same names), and a primitive is `gl_PrimitiveTriangleIndicesEXT[i]` or `gl_PrimitiveLineIndicesEXT[i]`. `SetMeshOutputCounts` is `SetMeshOutputsEXT`, `DispatchMesh` is `EmitMeshTasksEXT`, and what is handed on is a `taskPayloadSharedEXT` variable of both stages. **In the SPIR-V glslc writes for Vulkan 1.3 and later, the threads of a group of these two stages are named in the way a device takes only with the feature `maintenance4`** (`LocalSizeId`), which every Vulkan 1.3 device has and a program turns on.
- **Each function of a stage of ray tracing is a source of its own** (`<Class>.<Method>.rgen`, `.rmiss`, `.rchit`, `.rahit`, `.rint`, `.rcall`), for Vulkan 1.2 and later and with `--target-extension vulkan-ray-tracing` alone (`CS2X9001`), since a source of GLSL is one stage with one `main`. Each asks for the extension (`#extension GL_EXT_ray_tracing : require`) and has only what its function uses, with the bindings the HLSL target gives the same shader. What a ray carries into the function is a `rayPayloadInEXT` global, what is known of a hit a `hitAttributeEXT` global and what a callable function is given a `callableDataInEXT` global, which `main` hands the function. GLSL traces and calls through globals with a location, so `TraceRay`, `CallShader` and `ReportHit` are functions of the source that copy the struct into such a global and back, and `IgnoreHit()` and `AcceptHitAndEndSearch()` first write what the ray carries back to its global, because the statements of GLSL (`ignoreIntersectionEXT`, `terminateRayEXT`) end the function where they stand. The values of a ray are the built-in variables of the extension (`gl_LaunchIDEXT`, `gl_HitKindEXT`); a matrix is `transpose` of the one GLSL has. Such a build needs no `vulkan-ray-query`: glslc names no ray queries in a module without one.
- **A ray a function traces is written for Vulkan 1.2 and later and with `--target-extension vulkan-ray-query` alone** (`CS2X9001`), as for the HLSL target, and the scene has the binding the HLSL target gives it. Each stage that traces asks for the extension (`#extension GL_EXT_ray_query : require`), and a stage that does not names neither the extension nor the scene. The scene is `uniform accelerationStructureEXT`, a query a `rayQueryEXT`, and the members of a query the functions of the extension (`rayQueryProceedEXT`); `RayDesc` is a struct the source declares, and `TraceRayInline` a function of the stage, since GLSL takes the four numbers of a ray one by one. A matrix of a query is `transpose` of the one GLSL has, which is four columns of three.
- **A geometry function is held to what its API promises every device** (`CS2X9001`): 256 vertices and 1024 numbers from one run, for OpenGL, OpenGL ES and Vulkan alike. For Vulkan it is built only with `--target-extension vulkan-geometry`, as for the HLSL target. A buffer of elements and a texture that is written are in a geometry function what they are in a vertex function: OpenGL and OpenGL ES promise it none, and Vulkan lets it read buffers and write nothing. No extension names what a device may have beyond that yet.
- **The size of a point (`PSIZE`) in what a geometry function reads or appends is for OpenGL alone** (`gl_in[i].gl_PointSize`, `gl_PointSize`). OpenGL ES has it there by an extension of its own (`GL_EXT_geometry_point_size`) and Vulkan on a device with a feature (`shaderTessellationAndGeometryPointSize`), and no extension of CS2X names either yet (`CS2X9001`). The HLSL target has no such rule: `PSIZE` is a value like any other there, for Vulkan too.
- **A compute function is held to what its API promises every device** (`CS2X9001`). OpenGL: eight buffers of elements and eight textures that are written, at the slots 0 to 7, and a group of 1024 threads. OpenGL ES: four of each, at the slots 0 to 3, and a group of 128 threads. Vulkan: four of each in one function and a group of 128 threads, as for the HLSL target. No extension names what a device may have beyond that yet.
- **A compute function is a source of its own** (`<Class>.comp`), which says the threads of a group itself (`layout(local_size_x = ...) in;`) and is run with `glDispatchCompute`, or with `vkCmdDispatch` for Vulkan. A shader with one has no other stage.
- **For OpenGL the buffers of elements and the textures that are written are each counted by themselves**: a slot is the binding point of a shader storage block, or an image unit, and the source says it. An element has the layout `std430`, by rows, as for Vulkan.
- **A `double` needs a device that has it** (`shaderFloat64` of Vulkan; OpenGL has it from 4.0 on).
- **An OpenGL driver compiles the shader when a program loads it**, so an error of a driver is not seen in the build. A shader is therefore written by the specification of its version alone, and the build checks it with glslang, the reference compiler, where the machine has it.

## Metal shaders

A shader project that is written in the Metal Shading Language (MSL) is the same C#, and every rule of "HLSL shaders" holds for it under the same number. How a shader is written in the language is in `DOCS.md` ("The Metal target", "Metal versions"). What a version of the language has is different:

- **No version has `double`.** The real numbers of the language are `float`, of 32 bits. `CS2X1055`.
- **`long` and `ulong` are types from MSL 2.3 on.** `CS2X1054`.
- **`ReverseBits` is a function from MSL 2.1 on.** `CS2X1054`.
- Everything else a shader may use is in every version from MSL 1.1 on: `uint` and its vectors, the operators of bits, `switch`, `Texture2DArray`, `Load` of a texture, constant buffers, matrices that are not square, and writing an element of an array at an index that is computed when the shader runs.
- **There is no MSL 1.0.** It is the language of the first Metal of iOS, and CS2X writes shaders for the Mac.
- **No version has a geometry function.** Metal has no such stage, so the Metal core library has no `[Geometry]`, no `[PrimitiveId]` and no stream: a shader that names one is refused by the C# compiler (`CS0246`), and nothing emulates the stage.

- **A domain function is of MSL 1.2 and later, and no version has a hull function or a patch constant function** (`CS2X1054` for MSL 1.1). Metal has no hull stage: a program gives Metal the tessellation factors of each patch itself, and the domain function stands in place of the vertex function. So the Metal core library has `[Domain]`, `[DomainLocation]`, `[PrimitiveId]`, `[ArrayLength]` on a parameter and `PatchDomain.Triangle` and `Quad`, and no `[Hull]`, `[PatchConstant]`, `[TessFactor]`, `[InsideTessFactor]`, `[OutputControlPointId]`, `Partitioning`, `OutputTopology` and `PatchDomain.Isoline`: a shader that names one is refused by the C# compiler (`CS0246`, `CS0103`, `CS0117`). **A domain function of Metal reads the control points from the vertex buffers of the program**: an array, passed by value, of a struct marked `[VertexIn]`, with `[ArrayLength(n)]`, `n` from 1 to 32. Its other parameters are `[DomainLocation]` (a `Float3` in a triangle, a `Float2` in a quad) and `[PrimitiveId] uint`, and it returns a struct marked `[VertexOutPixelIn]`. Refused: another return value, a function without its shape, an array of another struct or without its length, a parameter that is none of the three or one of them twice or passed with `ref` or `out`, a second domain function in a class, and a domain function in a shader with a vertex function or a compute function. `CS2X1056`.

- **A mesh and an amplification function are of MSL 3.0 and later** (`CS2X1054` before). Metal calls the amplification function an object function. There is no extension for them: a Mac whose graphics hardware is not of `MTLGPUFamilyMetal3` makes no pipeline of them, which a program asks the device.

What only the emitter sees is `CS2X9501`:

- **A mesh function and an amplification function are sources of their own** (`<Class>.mesh.metal` with `mesh_main`, `<Class>.object.metal` with `object_main`). The mesh function writes through a `metal::mesh` of the language, made of the vertices, the primitives, the most of each and the topology, by functions of the stage (`cs2x_set_vertex`, `cs2x_set_triangle` or `cs2x_set_line`, `cs2x_set_primitive`); Metal counts the vertices itself, so `SetMeshOutputCounts` says the primitives alone (`set_primitive_count`). `DispatchMesh` is `set_threadgroups_per_grid` of the `mesh_grid_properties` Metal gives the object function, and what is handed on is an `object_data` reference marked `[[payload]]` in both. **The source says only the most threads of a group** (`max_total_threads_per_threadgroup`): a program names the threads in each direction when it draws (`drawMeshThreadgroups:threadsPerObjectThreadgroup:threadsPerMeshThreadgroup:`), from the metadata. What is handed on lies as the language lays out a struct, so it has another size than for the other targets (`MaxPayloadSize` of the metadata, which a program gives the pipeline as `payloadMemoryLength`). A mesh and an object function may write a buffer and a texture, which a vertex function may not.
- **The Metal target has no stages of ray tracing**: its core library has none of the six attributes, `[RayPayload]`, `BuiltInTriangleIntersectionAttributes` and the functions of the stages, so a shader that names one is refused by the C# compiler (CS0246, CS0103). A function of a Metal shader traces with a ray query.
- **The Metal target has no work graphs**: its core library has none of the types and attributes, so a shader that names one is refused by the C# compiler (CS0246).
- **A ray a function traces is of the Metal Shading Language 2.4 and later** (`CS2X1054` before), without an extension: a program asks the device whether it traces rays (`supportsRaytracing`). The scene is an acceleration structure of instances (`raytracing::instance_acceleration_structure`), an argument of the function of the stage with an index of the buffers (`[[buffer(n)]]`), which the constant buffers and the buffers of elements share, and every function that traces, or calls one that does, is given it. A query is a `raytracing::intersection_query<raytracing::instancing, raytracing::triangle_data>`, the flags of a ray are made the `intersection_params` of the language by a function of the stage, and the number a program gave an instance is its `userID`, so a program describes its instances with `MTLAccelerationStructureUserIDInstanceDescriptor`.
- **A domain function returns a position and its control points are made of what the program gives**: a field of a control point is no value Metal keeps itself (`SV_VertexID` and the like), and a control point has 31 values at most. The pixel function reads what the domain function returns, as it reads what a vertex function returns.
- **Which way the triangles of a patch turn, and how an edge is divided, is a setting of the pipeline of the program, not of the shader** (`tessellationOutputWindingOrder`, `tessellationPartitionMode`). The word of Metal for the turn is the one of OpenGL: `MTLWindingCounterClockwise` is what `OutputTopology.TriangleCW` is on the other targets (`DOCS.md`, "Hull and domain functions").

- **A vertex function returns a position** (`[Position]`). The other shader languages take a vertex function without one; Metal does not.
- **`Clip` and `Discard` are for a pixel function**, and for what only a pixel function calls. The language has no word that discards in a vertex function.
- **The pixel function reads what the vertex function returns.** It may read another struct, and fewer values, but each value it reads is one the vertex function returns, under the same semantic and with the same type.
- **A vertex function writes no buffer and no texture**, and a pixel function writes them from MSL 1.2 on. Apple's compiler takes no vertex function that returns a position and writes, in any version, and MSL 1.1 has no words for a pixel function that writes.
- **A texture that is written is read only where a texel is one number of 32 bits** (`RWTexture2D<float>`, `<int>`, `<uint>`), which every device reads and writes. A texture of four numbers is written alone, and reading a texel of it is refused.
- **A buffer of elements shares its indexes with the constant buffers, and a texture that is written with the textures.** An element lies as the language lays out a struct, and one element takes its size filled up to what its largest member needs.
- **Every version has compute functions, and the threads of a group are not in the source.** The Metal Shading Language has no word for them: a program names them when it runs the groups (`dispatchThreadgroups:threadsPerThreadgroup:`), and the file of the shader has them for that (`GroupSizeX`, `GroupSizeY`, `GroupSizeZ` of the stage). A compute function that reads a texel of a texture it writes is of MSL 1.2 and later, as for a pixel function (`CS2X9501`).
- **A function of a stage takes 31 buffers, 128 textures and 16 samplers**, a vertex has 31 values, and a pixel function writes the colors 0 to 7. A shader with more, or with a slot beyond them, is refused.

### What a shader does differently (Metal target)

A shader is the Metal Shading Language, and it computes what that language computes. Nothing is added to make it compute what .NET would, and where the Metal target differs from the HLSL and the GLSL target, that is here.

- **`a && b`, `a || b` and `c ? a : b` evaluate what C# evaluates**: the language leaves out the right-hand side where the left one decides, and the branch that is not taken, as GLSL does. The compilers of HLSL evaluate both.
- **`a % b` has the sign of `a`, as in C#.** For floats it is `fmod` of the language. For `int` and its vectors it is written out, `a - b * (a / b)`, since the language does not say what `%` of a negative integer is. `%` of `uint` is the operator of the language.
- **Apple's compiler computes floats with its fast math, which is what it does without being told otherwise, and CS2X tells it nothing.** It may reorder a sum, multiply and add in one step, and take it that no number is a NaN or an infinity: `IsNaN` and `IsInf` may then answer false for one that is, and a number computed with a NaN is not defined. A shader that needs such a number to be found does not have the means for it on this target.
- Numbers are otherwise those of the language and of the graphics hardware: a division of integers by zero gives what the hardware gives, and a `float` to `int` conversion out of range is not defined.
- **A constant buffer lies as the language lays out a struct, which is neither the packing of Direct3D nor `std140`.** A `float`, an `int` and a `uint` are 4 bytes at a multiple of 4; a `bool` is 1 byte; a `long` is 8 bytes at a multiple of 8; a vector of two is two numbers at a multiple of that; a vector of three and one of four are both four numbers at a multiple of that, so a `Float3` takes 16 bytes and the value after it is not packed into its last four; an element of an array is as large as the value alone; a struct starts at a multiple of the most its members need and is filled up to one. `float A; Float3 B; float C;` is 0, 16 and 32 here, where Direct3D has 0, 4 and 16 and `std140` 0, 16 and 28. A program that fills a buffer goes by the offsets of the metadata, which are those of this layout, and so differ from the ones the same shader has for the other targets.
- **A matrix lies in a buffer by its columns, as a program fills it for HLSL**, each column as a vector of the language. A column of three or four numbers takes 16 bytes, which is where `std140` has it, so a matrix of three or four rows has the bytes it has for Vulkan and OpenGL; a column of two numbers takes 8 bytes, where `std140` gives it 16. A matrix of C# is written as the matrix of the language with the same rows and columns, and a product as the same product, so a shader computes the same numbers.
- **A buffer, a texture and a sampler are bound by an index, each kind counted from 0 for itself**, as Direct3D counts its slots: `Slot` of the metadata is the index for `setVertexBuffer`, `setFragmentTexture` and `setFragmentSamplerState`. The vertex data of a program takes indexes of the same table of buffers as the constants of the vertex function, so a program gives its vertex streams indexes the shader does not use (`DOCS.md`, "The Metal target").
- **A value goes from the vertex function to the pixel function by its semantic** (`[[user(TEXCOORD0)]]`), as for Direct3D and for OpenGL, and by no number.
- **A field has the value it was declared with only when the program sets it.** The language has no value a buffer starts with, so it is in the metadata alone.
- A static field of a static class is a variable of the function of the stage that is set again for every vertex and every pixel, as in HLSL: nothing is kept from one run to the next, and the two stages do not share it.
- **Nothing is turned around.** The position a vertex function returns is handed on as it is. Metal has y pointing up and depth from 0 to 1, as Direct3D has.
- **`[Position]` in what a pixel function reads is the place of the pixel**, counted from the upper left corner as for Direct3D, and its fourth number is one divided by w, as for Vulkan and OpenGL.
- **The derivatives are those of the language.** `Ddx`, `Ddy` and `Fwidth` are `dfdx`, `dfdy` and `fwidth`.
- **A shader is built for Metal in one version** (`--target metal-2.3`; `DOCS.md`, "Graphics APIs"), and its file says which (`ShaderApi.Metal`, `ApiMajor`, `ApiMinor`). The libraries of its stages are compiled for the macOS that first had that Metal and are loaded by that macOS and every later one. The version of the language may be an older one than the Metal has; it decides what the shader may use, and the source does not differ with it. A platform that is named has to be a Mac whose macOS has that Metal (`--platform macos-12 --target metal-3.0` is an error of the command line); without `--platform` a shader is built on any machine.
- **Nothing of a shader for Metal is built only when it is named.** The target has no extensions (`--target-extension` is an error with it): a `double` does not exist in the language (`CS2X1055`), `long` and `ulong` are part of the language from MSL 2.3 on (`CS2X1054`), and what a Mac of the version may lack is not written.
- **A shader is always compiled when it is built.** The file holds the library of each stage and never its source, so an error of the compiler is an error of the build, and a build needs Apple's compiler (`DOCS.md`, "Compilers").
