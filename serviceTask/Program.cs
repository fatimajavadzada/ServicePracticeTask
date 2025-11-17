namespace array;

internal class Program
{
    static void Main(string[] args)
    {
        Helper helper = new Helper();
        int[] originalArray = { 1, 2, 3 };
        int newSize = 5;
        int[] resizedArray = Helper.ResizeArray(originalArray, newSize);
        Console.WriteLine("Resized Array: ");
        for (int i = 0; i < resizedArray.Length; i++)
        {
            Console.WriteLine(resizedArray[i]);
        }

        int[] array = { 1, 2, 3, 4, 5 };
        helper.AddElement(ref array, 6);
        Console.WriteLine(" New Array : ");
        for (int i = 0; i < array.Length; i++)
        {
            Console.WriteLine(array[i]);
        }
    }
}
public class Helper
{

    public static int[] ResizeArray(int[] originalArray, int newSize)
    {
        int[] resizedArray = new int[newSize];
        int elementsToCopy;
        if (originalArray.Length < newSize)
        {
            elementsToCopy = originalArray.Length;
        }
        else
        {
            elementsToCopy = newSize;
        }
        for (int i = 0; i < elementsToCopy; i++)
        {
            resizedArray[i] = originalArray[i];
        }
        return resizedArray;
    }
    public void AddElement(ref int[] array, int newElement)
    {
        int newSize = array.Length + 1;
        int[] newArray = new int[newSize];
        for (int i = 0; i < array.Length; i++)
        {
            newArray[i] = array[i];
        }
        newArray[newSize - 1] = newElement;
        array = newArray;
    }
    public void DeleteElement(ref int[] array, int index)
    {
        if (index < 0 || index >= array.Length)
        {
            Console.WriteLine("Index out of bounds");
            return;
        }
        int newSize = array.Length - 1;
        int[] newArray = new int[newSize];
        for (int i = 0, j = 0; i < array.Length; i++)
        {
            if (i != index)
            {
                newArray[j] = array[i];
                j++;
            }
        }
        array = newArray;
    }
}

