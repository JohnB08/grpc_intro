
/* Dette er en ekstrafil, der vi kikket på forskjellen mellom å passe verdityper som referanser, og vanlig passing av verdityper */
public class Calculator
{
    public int AddTwoWholeNumbers(int num1, int num2)
    {
        return num1 + num2;
    }

    //I denne metoden manipulerer vi direkte variablene vi får inn. Det er litt skummelt, siden dette kan påvirke nummerene på utsiden av metoden vår. vi kan permanent endre på verdien av num1 og num2
    public int AddTwoWholeNumbersByReference(ref int num1, ref int num2)
    {
        return num1 + num2;
    }
    public void Pas()
    {
        int num1 = 1;
        int num2 = 2;
        //Legg merke til at vi må markere num1 og num2 som referanser. 
        var result = AddTwoWholeNumbersByReference(ref num1, ref num2);
    }

}