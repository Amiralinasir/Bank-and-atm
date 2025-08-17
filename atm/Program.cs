using Classcart;
Console.WriteLine("********welcam to the bank*********");
Console.WriteLine("enter your numberscart");
string input;
string cardnum= Console.ReadLine();

if (cardnum.Length != 16)
{
    Console.WriteLine("hatman bayad 16 ragham bashad");
   
    Environment.Exit(0);
   


}
else
{
    Classcarts.cart1= cardnum;
}
Console.WriteLine("enter your ramz");
string pass= Console.ReadLine();
if(pass.Length != 4)
{
    Console.WriteLine("hatman bayad 4 ragham bashad");
    
    Environment.Exit(0);
   
}
else
{
    Classcarts.ramz = pass;
}
Console.WriteLine("enter your money");
decimal money =decimal.Parse( Console.ReadLine());
if (money<1000)
{
    Console.WriteLine("hatman bayad bishtar is 1000 bashad");

    Environment.Exit(0);

}
else
{
    Classcarts.mcart1 = money;
}
Console.WriteLine($"your cartnumber is {cardnum} and your ramz is {pass}");
Console.WriteLine( "\n\n\n********welcam to the ATM*********");
Console.WriteLine("enter your numberscart");
string card= Console.ReadLine();
if (card.Length != 16)
{
    Console.WriteLine("hatman bayad 16 ragham bashad");

    Environment.Exit(0);



}
else if (card != Classcarts.cart1)
{
    Console.WriteLine("your cartnumber is range");
    Environment.Exit(0);
}
Console.WriteLine( "enter your ramz");
string ramz = Console.ReadLine();
if (ramz.Length != 4)
{
    Console.WriteLine("hatman bayad 16 ragham bashad");

    Environment.Exit(0);



}
else if (ramz != Classcarts.ramz)
{
    Console.WriteLine("your ramz is range");
    Environment.Exit(0);
}
Console.WriteLine("\n\n\nenter your amaliat cartbecart=c and bardasht=b and mojodi=m");
input = Console.ReadLine();

if (!string.IsNullOrEmpty(input))
{
    char a = input[0];
    if (a == 'c')
    {

        Console.WriteLine("enter your secend cartnumber");
        Classcarts.cart2 = Console.ReadLine();
        if (Classcarts.cart2.Length != 16)
        {
            Console.WriteLine("hatman bayad 16 ragham bashad");

            Environment.Exit(0);
        }
        if (Classcarts.cart2 == Classcarts.cart1)
        {
            Console.WriteLine("shomare cart ashtebah ast");
        }
        Console.WriteLine("enter your mablagh");
        decimal mablagh = decimal.Parse(Console.ReadLine());
        string r = Classcarts.cartbecart(mablagh);
        Console.WriteLine(r);




    }
    else if (a == 'm')
    {
        decimal r = Classcarts.mcart1;
        Console.WriteLine(r);
    }
    else if (a == 'b')
    {
        Console.WriteLine("enter your mablagh");
        decimal pool = decimal.Parse(Console.ReadLine());
        if (pool <= Classcarts.mcart1)
        {
            decimal r = pool;
            Console.WriteLine("bardashti shoma ;");
            Console.WriteLine(r);
        }
        else
        {
            Console.WriteLine("mojodi kafi nist");
            Environment.Exit(0);
        }   
    }
}




    Console.ReadKey();


