/*
 * Siz həftəlik büdcənizi izləyirsiniz. Gündəlik büdcə
30 AZN, həftəlik büdcə 210 AZN-dir.

İstifadəçidən 7 günün xərcini oxuyun.

Çap edin:
   - həftəlik ümumi xərc
   - gündəlik orta xərc
   - ən çox və ən az xərclənən gün (gün nömrəsi ilə)
   - gündəlik büdcəni (30 AZN) aşan günlər
   - həftəlik büdcədən nə qədər qaldığı və ya nə qədər
     aşıldığı

Nümunə:
   1. gün: 25.40
   2. gün: 18
   3. gün: 42.50
   4. gün: 22.80
   5. gün: 35
   6. gün: 56.30
   7. gün: 15

   Həftəlik xərc: 215.00 AZN
   Gündəlik orta: 30.71 AZN
   Ən çox: 6. gün (56.30 AZN)
   Ən az: 7. gün (15.00 AZN)
   Büdcəni aşan günlər: 3, 5, 6
   Həftəlik büdcə 5.00 AZN aşıld
*/
double dailyBudget = 30;
double weeklyBudget = 210;
double [] dailyPrice = new double[7];
double weeklyExpense = 0;
double dailyAverage = 0;
double maxExpense = 0;
int maxExpenseDay = 0;
double minExpense = double.MaxValue;
int minExpenseDay = 0;
int overBudgetDaysCount = 0;
for (int i = 0; i < dailyPrice.Length; i++)
{
    Console.Write($"{i + 1}. gün: ");
    dailyPrice[i] = double.Parse(Console.ReadLine());
    weeklyExpense += dailyPrice[i];
}
dailyAverage = weeklyExpense / dailyPrice.Length;
for (int i = 0; i < dailyPrice.Length; i++)
{
    if (dailyPrice[i] > maxExpense)
    {
        maxExpense = dailyPrice[i];
        maxExpenseDay = i + 1;
    }
    if (dailyPrice[i] < minExpense)
    {
        minExpense = dailyPrice[i];
        minExpenseDay = i + 1;
    }
    
}
Console.WriteLine($"Həftəlik xərc: {weeklyExpense} AZN");
Console.WriteLine($"Gündəlik orta: {dailyAverage} AZN");
Console.WriteLine($"Ən çox: {maxExpenseDay}. gün ({maxExpense} AZN)");
Console.WriteLine($"Ən az: {minExpenseDay}. gün ({minExpense} AZN)");
for (int i = 0; i < dailyPrice.Length; i++)
{
    if (dailyPrice[i] > dailyBudget)
    {
        overBudgetDaysCount++;
        Console.Write($"Budceni asan gunler:{i + 1}, ");
    }
}
if (weeklyExpense > weeklyBudget)
{
    Console.WriteLine($"Həftəlik büdcə {weeklyExpense - weeklyBudget} AZN aşıldı");
}
