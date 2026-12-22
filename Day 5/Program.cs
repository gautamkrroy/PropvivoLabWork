



Character hero1 = new Character("arjun");
hero1.TakeDamage(20);

//hero1.health=999;

Console.WriteLine(hero1.health);
//hero1.name = "arjun";

Character hero2 = new Character("maya");
// hero2.name = "maya";


warrior w = new("thor");
mage m = new("merlin");

w.heavyslash();

m.castfireball();



    Console.WriteLine($"{hero1.name} - HP:{hero1.health}");
    Console.WriteLine($"{hero2.name} - HP:{hero2.health}");

