using SocialNetwork.Data;
using SocialNetwork.Models;

// Чтение входных данных
Console.WriteLine("Введите n и m через пробел:");
var nmInput = Console.ReadLine()?.Split(' ');
if (nmInput == null || nmInput.Length < 2) return;

int n = int.Parse(nmInput[0]);
int m = int.Parse(nmInput[1]);

Console.WriteLine("Введите количество операций q:");
int q = int.Parse(Console.ReadLine() ?? "0");

// Инициализация базы данных
using var context = new SocialNetworkContext();
await context.Database.EnsureDeletedAsync();
await context.Database.EnsureCreatedAsync();

// Инициализация пользователей
for (int i = 1; i <= n; i++)
{
    context.Users.Add(new User { Id = i, ParentId = i, Size = 1 });
}
await context.SaveChangesAsync();

// Функция поиска корня с сжатием пути
async Task<int> FindAsync(int x)
{
    var user = await context.Users.FindAsync(x);
    if (user == null) return x;

    if (user.ParentId != x)
    {
        var root = await FindAsync(user.ParentId);
        user.ParentId = root;
        await context.SaveChangesAsync();
    }
    return user.ParentId;
}

// Функция объединения
async Task<bool> UnionAsync(int x, int y)
{
    var rootX = await FindAsync(x);
    var rootY = await FindAsync(y);

    if (rootX == rootY) return true;

    var userX = await context.Users.FindAsync(rootX);
    var userY = await context.Users.FindAsync(rootY);

    if (userX == null || userY == null) return false;

    var newSize = userX.Size + userY.Size;
    if (newSize > m) return false;

    if (userX.Size < userY.Size)
    {
        userX.ParentId = rootY;
        userY.Size += userX.Size;
    }
    else
    {
        userY.ParentId = rootX;
        userX.Size += userY.Size;
    }

    await context.SaveChangesAsync();
    return true;
}

// Обработка операций
Console.WriteLine($"Введите {q} операций (A x y, E x y, S x):");
for (int i = 0; i < q; i++)
{
    var input = Console.ReadLine()?.Split(' ');
    if (input == null || input.Length < 2) continue;

    var op = input[0];
    
    switch (op)
    {
        case "A":
            var xa = int.Parse(input[1]);
            var ya = int.Parse(input[2]);
            var rootXa = await FindAsync(xa);
            var rootYa = await FindAsync(ya);
            var userXa = await context.Users.FindAsync(rootXa);
            var userYa = await context.Users.FindAsync(rootYa);
            
            if (userXa == null || userYa == null) break;
            
            var currentSize = userXa.Size + (rootXa == rootYa ? 0 : userYa.Size);
            
            if (rootXa == rootYa || await UnionAsync(xa, ya))
            {
                Console.WriteLine($"Совмещение {xa} и {ya} успешно");
            }
            else
            {
                Console.WriteLine($"Ошибка: Превышен лимит {m} людей в сообществе");
            }
            break;
            
        case "E":
            var xe = int.Parse(input[1]);
            var ye = int.Parse(input[2]);
            var result = await FindAsync(xe) == await FindAsync(ye) ? "Yes" : "No";
            Console.WriteLine(result);
            break;
            
        case "S":
            var xs = int.Parse(input[1]);
            var root = await FindAsync(xs);
            var user = await context.Users.FindAsync(root);
            if (user != null)
            {
                Console.WriteLine(user.Size);
            }
            break;
    }
}