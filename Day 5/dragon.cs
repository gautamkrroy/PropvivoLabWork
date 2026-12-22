class dragon : Character, Iflyable { 

    public dragon : Character ,Iflyable{
    }

    public override void attack()
    {
        Console.WriteLine($"{name} brethes fire ");

    }
    public void fly()
    {
        Console.WriteLine ($"{name} takes flight ");
    }
}


