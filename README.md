# ConcurrentTasksExercises

20 C# console exercises about async and await, concurrent tasks, timeouts, exceptions and semaphores. Each exercise has its own file, namespace and async Main method, as required by the assignment.

## Requirements

- .NET 8 SDK or newer with the .NET 8 targeting pack
- Internet access for exercises 7, 12 and 16 (JSONPlaceholder)

## Run an exercise

Open ConcurrentTasksExercises.csproj in Visual Studio. In project Properties → Application → General, select the Startup object (for example Exercise01.Program). Run with Ctrl+F5.

Alternatively set the StartupObject property in the project file to the namespace of the desired exercise, for example Exercise20.Program, then run:

```bash
dotnet run --project ConcurrentTasksExercises.csproj
```

By default, StartupObject is Exercise01.Program. The file exercises (8 and 20) create their output in the application output directory (bin/Debug/net8.0 for a Debug build). Timings and concurrent completion order may vary slightly.

## Exercises

| # | Exercise | Entry point |
|---|---|---|
| 1 | [TwoCoffees](Exercise01_TwoCoffees.cs) | Exercise01.Program |
| 2 | [Breakfast](Exercise02_Breakfast.cs) | Exercise02.Program |
| 3 | [StillSlow](Exercise03_StillSlow.cs) | Exercise03.Program |
| 4 | [DiceForThreePlayers](Exercise04_DiceForThreePlayers.cs) | Exercise04.Program |
| 5 | [WeatherInThreeCities](Exercise05_WeatherInThreeCities.cs) | Exercise05.Program |
| 6 | [GradingInALoop](Exercise06_GradingInALoop.cs) | Exercise06.Program |
| 7 | [ThreePostsAtOnce](Exercise07_ThreePostsAtOnce.cs) | Exercise07.Program |
| 8 | [SchoolWeekFiles](Exercise08_SchoolWeekFiles.cs) | Exercise08.Program |
| 9 | [FastestPizza](Exercise09_FastestPizza.cs) | Exercise09.Program |
| 10 | [WhenAnyReturnsATask](Exercise10_WhenAnyReturnsATask.cs) | Exercise10.Program |
| 11 | [Timeout](Exercise11_Timeout.cs) | Exercise11.Program |
| 12 | [DownloadWithATimeout](Exercise12_DownloadWithATimeout.cs) | Exercise12.Program |
| 13 | [TicketCheck](Exercise13_TicketCheck.cs) | Exercise13.Program |
| 14 | [LostException](Exercise14_LostException.cs) | Exercise14.Program |
| 15 | [OneFailsTheOthersFinish](Exercise15_OneFailsTheOthersFinish.cs) | Exercise15.Program |
| 16 | [WhichPostsExist](Exercise16_WhichPostsExist.cs) | Exercise16.Program |
| 17 | [AwaitInsideLock](Exercise17_AwaitInsideLock.cs) | Exercise17.Program |
| 18 | [FittingRoom](Exercise18_FittingRoom.cs) | Exercise18.Program |
| 19 | [ForgottenRelease](Exercise19_ForgottenRelease.cs) | Exercise19.Program |
| 20 | [SafeLogFile](Exercise20_SafeLogFile.cs) | Exercise20.Program |
