using src;
using System;
using System.Diagnostics;

Console.Write("Choose a slot length(minute): ");
int slot_length = int.Parse(Console.ReadLine());

var creator = MatrixCreator.Instance;
creator.slot_length = slot_length;
creator.createMatrix();
creator.printMatrix();
int[,] matrix = creator.matrix;

Console.Write("Choose a method(sequential: 1, d&c: 2): ");
int method = int.Parse(Console.ReadLine());
string method_name = "";
AlgorithmMethods solver;
if(method == 1)
{
  solver = new SequantialMethod(matrix);
  method_name = "Sequential";
}else if(method == 2)
{
  solver = new DivideConquerMethod(matrix);
  method_name = "D&C";
}
else
{
  Console.WriteLine("Invalid method choice. Please run the program again and select 1 or 2.");
  return;
}

List<double> total_ms = new List<double>();
int N = 20;
for(int i=0; i<N; i++)
{
  Stopwatch stopwatch = new Stopwatch();
  GC.Collect();
  GC.WaitForPendingFinalizers();
  stopwatch.Start();
  solver.solve();
  stopwatch.Stop();
  double time_ms = stopwatch.Elapsed.TotalMilliseconds;
  total_ms.Add(time_ms);
  Console.WriteLine($"{i+1}. Run: {time_ms} - {method_name}");
}
double mean = total_ms.Average();
double sum_sqrts = total_ms.Sum(val => Math.Pow(val - mean, 2));
double stdDev = Math.Sqrt(sum_sqrts / (N-1));

if (solver.best_row_index.Any())
{
    solver.best_row_index.Sort();
    int best_row = solver.best_row_index.First();
    var other_indices = solver.best_row_index.Skip(1);

    Console.Write($"Best Count: {solver.best_count}, Best Row Index: {best_row}");

    if (other_indices.Any())
    {
        Console.Write($", Also theese row indexes has the same count: {string.Join(", ", other_indices)}");
    }
    Console.WriteLine($", Mean Time: {mean}, StDev: {stdDev}");
}
