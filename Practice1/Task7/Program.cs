// а) Известны два катета - найти гипотенузу
double cathetusA = 3;
double cathetusB = 4;
double hypotenuse = Math.Sqrt(cathetusA * cathetusA + cathetusB * cathetusB);

Console.WriteLine($"Катеты: {cathetusA} и {cathetusB}. Гипотенуза: {hypotenuse:F2}");

// б) Известен один катет и гипотенуза - найти второй катет
double knownCathetus = 5;
double knownHypotenuse = 13;
double secondCathetus = Math.Sqrt(knownHypotenuse * knownHypotenuse - knownCathetus * knownCathetus);

Console.WriteLine($"Катет: {knownCathetus} и гипотенуза: {knownHypotenuse}. Второй катет: {secondCathetus:F2}");
