using Task_18_AnimalVoiceProgram;
class Program
{
    static void Main()
    {
        Animal a1 = new Dog();
        Animal a2 = new Cat();

        a1.MakeSound();
        a2.MakeSound();
    }
}