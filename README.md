# PC-SUGGESTER

Windows app that reads your PC's graphics card, CPU, RAM and free storage, and is meant to suggest the hardware you need for the programs and games you pick.

![Main window](docs/main.png)

*Hardware values in the screenshot are examples.*

## Status

Reading your hardware works. Suggestions are **not finished**: the calculation is in place, but the `APPS` table that holds each program's requirements is still empty. Until it is filled, **Calculate** only lists the programs it has no data for.

To add a program, insert a row into `APPS` in `PCSUGGESTER/PCSUGGESTERDB.db`:

| Column | Value |
|---|---|
| `APPNAME` | The name exactly as shown in the app's list |
| `GPU` | A `CardName` from the `GPU` table |
| `CPU` | A `CPUNAME` from the `CPU` table |
| `RAM` | Amount in GB, for example `16` |

The `GPU` and `CPU` tables are treated as ordered from fastest to slowest, and the app suggests the most demanding part among your selections.

## Run it

You need Windows and Visual Studio with the **.NET desktop development** workload (.NET Framework 4.7.2).

1. Clone the repo and open `PCSUGGESTER.sln`.
2. Let Visual Studio restore the NuGet packages, then press <kbd>F5</kbd>.

## Built with

C#, WinForms, WMI, .NET Framework 4.7.2, SQLite
