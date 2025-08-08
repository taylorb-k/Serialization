using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

[Serializable]
public class Event
{
    public int EventNumber { get; set; }
    public string Location { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // Create an Event object and set properties
        Event eventObj = new Event
        {
            EventNumber = 1,
            Location = "Calgary"
        };

        // Serialize the object to a file
        SerializeEvent(eventObj, "event.txt");

        // Deserialize the object from the file
        Event deserializedEvent = DeserializeEvent("event.txt");

        // Display the deserialized values
        Console.WriteLine(deserializedEvent.EventNumber);
        Console.WriteLine(deserializedEvent.Location);
        Console.WriteLine("Tech Competition");

        // Call the ReadFromFile method
        ReadFromFile();

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void SerializeEvent(Event eventObj, string fileName)
    {
        // Create a binary formatter to serialize the object
        BinaryFormatter formatter = new BinaryFormatter();

        // Create a file stream to write to the file
        using (FileStream stream = new FileStream(fileName, FileMode.Create))
        {
            // Serialize the object to the file
            formatter.Serialize(stream, eventObj);
        }
    }

    static Event DeserializeEvent(string fileName)
    {
        // Create a binary formatter to deserialize the object
        BinaryFormatter formatter = new BinaryFormatter();

        // Create a file stream to read from the file
        using (FileStream stream = new FileStream(fileName, FileMode.Open))
        {
            // Deserialize the object from the file
            return (Event)formatter.Deserialize(stream);
        }
    }

    static void ReadFromFile()
    {
        string fileName = "hackathon.txt";
        string word = "Hackathon";

        // Write the word to the file using StreamWriter
        using (StreamWriter writer = new StreamWriter(fileName))
        {
            writer.Write(word);
        }

        Console.WriteLine("In Word: " + word);

        // Read characters using FileStream and Seek
        using (FileStream fs = new FileStream(fileName, FileMode.Open))
        {
            // Get the first character
            fs.Seek(0, SeekOrigin.Begin);
            int firstChar = fs.ReadByte();
            Console.WriteLine("The First Character is: \"" + (char)firstChar + "\"");

            // Get the middle character
            fs.Seek(word.Length / 2, SeekOrigin.Begin);
            int middleChar = fs.ReadByte();
            Console.WriteLine("The Middle Character is: \"" + (char)middleChar + "\"");

            // Get the last character
            fs.Seek(word.Length - 1, SeekOrigin.Begin);
            int lastChar = fs.ReadByte();
            Console.WriteLine("The Last Character is: \"" + (char)lastChar + "\"");
        }
    }
}
