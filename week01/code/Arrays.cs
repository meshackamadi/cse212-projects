public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        // TODO Problem 1 Start
        // Remember: Using comments in your program, write down your process for solving this problem
        // step by step before you write the code. The plan should be clear enough that it could
        // be implemented by another person.
        
        /*
        PLAN FOR MultiplesOf:
        1. Create a new double array with the specified length
        2. For each index i from 0 to length-1:
           a. Calculate the value at position i as number * (i + 1)
           b. Store this value in the array at position i
        3. Return the completed array
        
        Example: MultiplesOf(3, 5)
        - i=0: 3 * (0+1) = 3 -> array[0] = 3
        - i=1: 3 * (1+1) = 6 -> array[1] = 6
        - i=2: 3 * (2+1) = 9 -> array[2] = 9
        - i=3: 3 * (3+1) = 12 -> array[3] = 12
        - i=4: 3 * (4+1) = 15 -> array[4] = 15
        Result: {3, 6, 9, 12, 15}
        */
        
        double[] result = new double[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = number * (i + 1);
        }
        return result;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // TODO Problem 2 Start
        // Remember: Using comments in your program, write down your process for solving this problem
        // step by step before you write the code. The plan should be clear enough that it could
        // be implemented by another person.
        
        /*
        PLAN FOR RotateListRight:
        1. Calculate the split point: data.Count - amount
           This is where we'll split the list into two parts:
           - Left part: elements from index 0 to (splitPoint - 1)
           - Right part: elements from index splitPoint to the end
        
        2. Get the right part using GetRange(splitPoint, amount)
           These are the elements that will move to the front
        
        3. Get the left part using GetRange(0, splitPoint)
           These are the elements that will move to the back
        
        4. Clear the original list
        
        5. Add the right part elements to the list first
           (this puts them at the front)
        
        6. Add the left part elements to the list next
           (this puts them at the back)
        
        Example: data = {1, 2, 3, 4, 5, 6, 7, 8, 9}, amount = 3
        - splitPoint = 9 - 3 = 6
        - rightPart = GetRange(6, 3) = {7, 8, 9}
        - leftPart = GetRange(0, 6) = {1, 2, 3, 4, 5, 6}
        - Clear list
        - Add rightPart: {7, 8, 9}
        - Add leftPart: {7, 8, 9, 1, 2, 3, 4, 5, 6}
        Result: {7, 8, 9, 1, 2, 3, 4, 5, 6}
        */
        
        int splitPoint = data.Count - amount;
        
        // Get the right part (elements that will go to the front)
        List<int> rightPart = data.GetRange(splitPoint, amount);
        
        // Get the left part (elements that will go to the back)
        List<int> leftPart = data.GetRange(0, splitPoint);
        
        // Clear the original list
        data.Clear();
        
        // Add right part first, then left part
        data.AddRange(rightPart);
        data.AddRange(leftPart);
    }
}