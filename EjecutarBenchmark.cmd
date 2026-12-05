@echo off
cd /d "%~dp0"
dotnet run --project ShellSort.Benchmark -c Release -- --sizes 100,1000,10000,50000,100000 --types int,double,decimal,char,string --reps 3 --out Resultados_locales --trace
pause
