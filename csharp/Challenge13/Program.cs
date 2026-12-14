using System;

Console.WriteLine("AI Code Evaluation - Challenge 13\n");

decimal totalPayroll = 0m;

ProcessEmployee("Mike", 40, 20m);
ProcessEmployee("Sarah", 45, 25m);
ProcessEmployee("Chris", 30, 18m);
ProcessEmployee("David", 50, 22m);
ProcessEmployee("Taylor", 0, 20m);
ProcessEmployee("James", 85, 25m);
ProcessEmployee("Test 1", 39, 20m);
ProcessEmployee("Test 2", 41, 20m);
ProcessEmployee("Test 3", 80, 20m);
ProcessEmployee("Test 4", 81, 20m);
ProcessEmployee("Test 5", -1, 20m);
ProcessEmployee("Test 6", 40, 0m);
ProcessEmployee("Test 7", 40, -20m);

Console.WriteLine($"Total Payroll: {totalPayroll:C}");

void ProcessEmployee(string name, int hours, decimal rate)
{
    Console.WriteLine($"Employee: {name}");

    if (hours < 0 || hours > 80 || rate <= 0)
    {
        Console.WriteLine("Payroll entry rejected.\n");
        return;
    }

    int regularHours = Math.Min(hours, 40);
    int overtimeHours = Math.Max(hours - 40, 0);

    decimal regularPay = regularHours * rate;
    decimal overtimePay = overtimeHours * rate * 1.5m;
    decimal grossPay = regularPay + overtimePay;

    totalPayroll += grossPay;

    Console.WriteLine($"Hours worked: {hours}");
    Console.WriteLine($"Hourly rate: {rate:C}");
    Console.WriteLine($"Regular pay: {regularPay:C}");
    Console.WriteLine($"Overtime pay: {overtimePay:C}");
    Console.WriteLine($"Gross pay: {grossPay:C}");
    Console.WriteLine();
}