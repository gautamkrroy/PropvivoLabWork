
using System;

namespace ConsoleApp4
{
  //  Encapsulation
    class Character
    {
        public string Name;

        public virtual void Attack()
        {
            Console.WriteLine(Name + " attacks using a basic attack.");
        }
    }

    // Inheritance
    class Warrior : Character
    {
        public override void Attack()
        {
            Console.WriteLine(Name + " attacks using a sword!");
        }
    }

    class Mage : Character
    {
        public override void Attack()
        {
            Console.WriteLine(Name + " attacks using magic!");
        }
    }

    // Abstraction
    interface IFlyable
    {
        void Fly();
    }

    class Dragon : Character, IFlyable
    {
        public override void Attack()
        {
            Console.WriteLine(Name + " attacks using fire!");
        }

        public void Fly()
        {
            Console.WriteLine(Name + " is flying in the sky!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Character warrior = new Warrior();
            warrior.Name = "Thor";

            Character mage = new Mage();
            mage.Name = "Merlin";

            Dragon dragon = new Dragon();
            dragon.Name = "Draco";

            warrior.Attack();
            mage.Attack();

            dragon.Attack();
            dragon.Fly();
        }
    }
}

