public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    /// <summary>
    /// Insert a value into the BST. Only unique values are allowed.
    /// If the value already exists, it is not added.
    /// </summary>
    public void Insert(int value)
    {
        // Problem 1: Insert Unique Values Only

        // If the value already exists, do nothing (return)
        if (value == Data)
            return;

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else // value > Data
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    /// <summary>
    /// Search for a value in the BST.
    /// Returns true if the value is found, false otherwise.
    /// </summary>
    public bool Contains(int value)
    {
        // Problem 2: Contains

        // Base Case: If the current node's data matches the value
        if (value == Data)
            return true;

        // If the value is less than current data, search left
        if (value < Data)
        {
            // If left child is null, value not found
            if (Left is null)
                return false;
            // Otherwise, recursively search left subtree
            return Left.Contains(value);
        }
        else // value > Data
        {
            // If right child is null, value not found
            if (Right is null)
                return false;
            // Otherwise, recursively search right subtree
            return Right.Contains(value);
        }
    }

    /// <summary>
    /// Get the height of the tree (or subtree).
    /// Height is defined as 1 + the maximum height of left or right subtree.
    /// A tree with only a root node has height 1.
    /// </summary>
    public int GetHeight()
    {
        // Problem 4: Tree Height

        // Get the height of the left subtree (0 if null)
        int leftHeight = Left?.GetHeight() ?? 0;

        // Get the height of the right subtree (0 if null)
        int rightHeight = Right?.GetHeight() ?? 0;

        // Return 1 + the maximum of left and right heights
        return 1 + Math.Max(leftHeight, rightHeight);
    }
}