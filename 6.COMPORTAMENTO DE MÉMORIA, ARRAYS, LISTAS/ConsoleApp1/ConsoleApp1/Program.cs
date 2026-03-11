/* int saleAmount = 1001;
int discount = saleAmount > 1000 ? 100 : 50;
Console.WriteLine($"Discount: {discount}"); */

Random Dice = new Random();
string Result = Dice.Next() % 2 ==  0 ? "Head" : "tails";
Console.WriteLine(Result);
