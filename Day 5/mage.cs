using System.Security.Cryptography.X509Certificates;

class mage : Character
{
    public mage(string name): base(name)
    {
        public void castfireball()
        {
            Console.WriteLine($"{name} casts fireball!");
        }



    public override void attack()
    {
        Console.WriteLine($"{name} swings sword");
    }
}

    }
}
