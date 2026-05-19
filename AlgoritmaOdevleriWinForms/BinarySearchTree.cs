namespace AlgoritmaOdevleriWinForms;

public sealed class BstNode
{
    public int Value { get; set; }
    public BstNode? Left { get; set; }
    public BstNode? Right { get; set; }

    public BstNode(int value)
    {
        Value = value;
    }
}

public sealed class BinarySearchTree
{
    public BstNode? Root { get; private set; }

    public void Clear()
    {
        Root = null;
    }

    public void Insert(int value)
    {
        Root = Insert(Root, value);
    }

    public bool Contains(int value)
    {
        var current = Root;

        while (current is not null)
        {
            if (value == current.Value)
            {
                return true;
            }

            current = value < current.Value ? current.Left : current.Right;
        }

        return false;
    }

    public void Delete(int value)
    {
        Root = Delete(Root, value);
    }

    public List<int> Preorder()
    {
        var values = new List<int>();
        Preorder(Root, values);
        return values;
    }

    public List<int> Inorder()
    {
        var values = new List<int>();
        Inorder(Root, values);
        return values;
    }

    public List<int> Postorder()
    {
        var values = new List<int>();
        Postorder(Root, values);
        return values;
    }

    private static BstNode Insert(BstNode? node, int value)
    {
        if (node is null)
        {
            return new BstNode(value);
        }

        if (value < node.Value)
        {
            node.Left = Insert(node.Left, value);
        }
        else if (value > node.Value)
        {
            node.Right = Insert(node.Right, value);
        }

        return node;
    }

    private static BstNode? Delete(BstNode? node, int value)
    {
        if (node is null)
        {
            return null;
        }

        if (value < node.Value)
        {
            node.Left = Delete(node.Left, value);
            return node;
        }

        if (value > node.Value)
        {
            node.Right = Delete(node.Right, value);
            return node;
        }

        if (node.Left is null)
        {
            return node.Right;
        }

        if (node.Right is null)
        {
            return node.Left;
        }

        var successor = FindMin(node.Right);
        node.Value = successor.Value;
        node.Right = Delete(node.Right, successor.Value);
        return node;
    }

    private static BstNode FindMin(BstNode node)
    {
        while (node.Left is not null)
        {
            node = node.Left;
        }

        return node;
    }

    private static void Preorder(BstNode? node, List<int> values)
    {
        if (node is null)
        {
            return;
        }

        values.Add(node.Value);
        Preorder(node.Left, values);
        Preorder(node.Right, values);
    }

    private static void Inorder(BstNode? node, List<int> values)
    {
        if (node is null)
        {
            return;
        }

        Inorder(node.Left, values);
        values.Add(node.Value);
        Inorder(node.Right, values);
    }

    private static void Postorder(BstNode? node, List<int> values)
    {
        if (node is null)
        {
            return;
        }

        Postorder(node.Left, values);
        Postorder(node.Right, values);
        values.Add(node.Value);
    }
}
