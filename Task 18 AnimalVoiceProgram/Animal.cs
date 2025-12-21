namespace Task_18_AnimalVoiceProgram
{
    internal class Animal
    {
       public string Name { get; set; }
       public virtual void MakeSound()
        {
            Console.WriteLine("Voice");
        }
    }
   
    class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("HAV HAW");
        }
    }
    class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Miyaw miyaw");
        }
    }
}