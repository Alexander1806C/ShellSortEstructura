@echo off
cd /d "%~dp0"
dotnet run --project ShellSort.Benchmark -c Release -- --test
pause
