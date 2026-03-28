using LegacyDz1_2;

class Program
{
    static async Task Main(string[] args)
    {
        //1
        Imports.MessageBox(IntPtr.Zero, "I am Nikita.", "Hello.", 0);
        Imports.MessageBox(IntPtr.Zero, "A student in the ItStep academy.", "I am also.", 0);
        //2
        int btn1 = Imports.MessageBox(IntPtr.Zero, "Are you ready for the music show?.", "Confirm", 1);
        if (btn1 == 1)
        {
            Imports.Beep(1000, 1000);
            await Task.Delay(1000); //я не чую кернклівський біп тому не буде звуковіх сигнлів
            Imports.Beep(2000, 2000);
            await Task.Delay(1000);
            Imports.Beep(1000, 1000);
        }
        else
        {
            Console.WriteLine("Ok. :(");
        }
    }
}