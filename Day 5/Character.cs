
    class Character
    {
        public string name;
    //public int health =100;
    public int health { get; private set; } = 100;




    public void TakeDamage(int damage)
    {
        if(damage<=0) return;
        health -= damage;
    }
    public Character(string Name)
    {
        name=Name;
    }
       
    public virtual void attack()
    {
        Console.WriteLine($"{name} attacks!");
    }

    public void attack(int power)
    {
        Console.WriteLine($"{name} deals {power} dmg!");
    }







}

