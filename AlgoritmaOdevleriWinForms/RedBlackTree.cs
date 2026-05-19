namespace AlgoritmaOdevleriWinForms;

public enum NodeColor
{
    Red,
    Black
}

public sealed class RedBlackNode
{
    public int Value { get; set; }
    public NodeColor Color { get; set; }
    public RedBlackNode Left { get; set; } = null!;
    public RedBlackNode Right { get; set; } = null!;
    public RedBlackNode Parent { get; set; } = null!;

    public RedBlackNode(int value, NodeColor color)
    {
        Value = value;
        Color = color;
    }
}

public sealed class RedBlackTree
{
    public RedBlackNode Nil { get; }
    public RedBlackNode Root { get; private set; }

    public RedBlackTree()
    {
        Nil = new RedBlackNode(0, NodeColor.Black);
        Nil.Left = Nil;
        Nil.Right = Nil;
        Nil.Parent = Nil;
        Root = Nil;
    }

    public void Clear()
    {
        Root = Nil;
    }

    public bool Contains(int value)
    {
        return SearchNode(value) != Nil;
    }

    public void Insert(int value)
    {
        if (Contains(value))
        {
            return;
        }

        var node = new RedBlackNode(value, NodeColor.Red)
        {
            Left = Nil,
            Right = Nil,
            Parent = Nil
        };

        var parent = Nil;
        var current = Root;

        while (current != Nil)
        {
            parent = current;
            current = node.Value < current.Value ? current.Left : current.Right;
        }

        node.Parent = parent;

        if (parent == Nil)
        {
            Root = node;
        }
        else if (node.Value < parent.Value)
        {
            parent.Left = node;
        }
        else
        {
            parent.Right = node;
        }

        FixInsert(node);
    }

    public void Delete(int value)
    {
        var node = SearchNode(value);
        if (node == Nil)
        {
            return;
        }

        var y = node;
        var yOriginalColor = y.Color;
        RedBlackNode x;

        if (node.Left == Nil)
        {
            x = node.Right;
            Transplant(node, node.Right);
        }
        else if (node.Right == Nil)
        {
            x = node.Left;
            Transplant(node, node.Left);
        }
        else
        {
            y = Minimum(node.Right);
            yOriginalColor = y.Color;
            x = y.Right;

            if (y.Parent == node)
            {
                x.Parent = y;
            }
            else
            {
                Transplant(y, y.Right);
                y.Right = node.Right;
                y.Right.Parent = y;
            }

            Transplant(node, y);
            y.Left = node.Left;
            y.Left.Parent = y;
            y.Color = node.Color;
        }

        if (yOriginalColor == NodeColor.Black)
        {
            FixDelete(x);
        }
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

    public RedBlackNode SearchNode(int value)
    {
        var current = Root;

        while (current != Nil)
        {
            if (value == current.Value)
            {
                return current;
            }

            current = value < current.Value ? current.Left : current.Right;
        }

        return Nil;
    }

    private void RotateLeft(RedBlackNode x)
    {
        var y = x.Right;
        x.Right = y.Left;

        if (y.Left != Nil)
        {
            y.Left.Parent = x;
        }

        y.Parent = x.Parent;

        if (x.Parent == Nil)
        {
            Root = y;
        }
        else if (x == x.Parent.Left)
        {
            x.Parent.Left = y;
        }
        else
        {
            x.Parent.Right = y;
        }

        y.Left = x;
        x.Parent = y;
    }

    private void RotateRight(RedBlackNode y)
    {
        var x = y.Left;
        y.Left = x.Right;

        if (x.Right != Nil)
        {
            x.Right.Parent = y;
        }

        x.Parent = y.Parent;

        if (y.Parent == Nil)
        {
            Root = x;
        }
        else if (y == y.Parent.Right)
        {
            y.Parent.Right = x;
        }
        else
        {
            y.Parent.Left = x;
        }

        x.Right = y;
        y.Parent = x;
    }

    private void FixInsert(RedBlackNode node)
    {
        while (node.Parent.Color == NodeColor.Red)
        {
            if (node.Parent == node.Parent.Parent.Left)
            {
                var uncle = node.Parent.Parent.Right;

                if (uncle.Color == NodeColor.Red)
                {
                    node.Parent.Color = NodeColor.Black;
                    uncle.Color = NodeColor.Black;
                    node.Parent.Parent.Color = NodeColor.Red;
                    node = node.Parent.Parent;
                }
                else
                {
                    if (node == node.Parent.Right)
                    {
                        node = node.Parent;
                        RotateLeft(node);
                    }

                    node.Parent.Color = NodeColor.Black;
                    node.Parent.Parent.Color = NodeColor.Red;
                    RotateRight(node.Parent.Parent);
                }
            }
            else
            {
                var uncle = node.Parent.Parent.Left;

                if (uncle.Color == NodeColor.Red)
                {
                    node.Parent.Color = NodeColor.Black;
                    uncle.Color = NodeColor.Black;
                    node.Parent.Parent.Color = NodeColor.Red;
                    node = node.Parent.Parent;
                }
                else
                {
                    if (node == node.Parent.Left)
                    {
                        node = node.Parent;
                        RotateRight(node);
                    }

                    node.Parent.Color = NodeColor.Black;
                    node.Parent.Parent.Color = NodeColor.Red;
                    RotateLeft(node.Parent.Parent);
                }
            }
        }

        Root.Color = NodeColor.Black;
    }

    private void FixDelete(RedBlackNode node)
    {
        while (node != Root && node.Color == NodeColor.Black)
        {
            if (node == node.Parent.Left)
            {
                var sibling = node.Parent.Right;

                if (sibling.Color == NodeColor.Red)
                {
                    sibling.Color = NodeColor.Black;
                    node.Parent.Color = NodeColor.Red;
                    RotateLeft(node.Parent);
                    sibling = node.Parent.Right;
                }

                if (sibling.Left.Color == NodeColor.Black && sibling.Right.Color == NodeColor.Black)
                {
                    sibling.Color = NodeColor.Red;
                    node = node.Parent;
                }
                else
                {
                    if (sibling.Right.Color == NodeColor.Black)
                    {
                        sibling.Left.Color = NodeColor.Black;
                        sibling.Color = NodeColor.Red;
                        RotateRight(sibling);
                        sibling = node.Parent.Right;
                    }

                    sibling.Color = node.Parent.Color;
                    node.Parent.Color = NodeColor.Black;
                    sibling.Right.Color = NodeColor.Black;
                    RotateLeft(node.Parent);
                    node = Root;
                }
            }
            else
            {
                var sibling = node.Parent.Left;

                if (sibling.Color == NodeColor.Red)
                {
                    sibling.Color = NodeColor.Black;
                    node.Parent.Color = NodeColor.Red;
                    RotateRight(node.Parent);
                    sibling = node.Parent.Left;
                }

                if (sibling.Right.Color == NodeColor.Black && sibling.Left.Color == NodeColor.Black)
                {
                    sibling.Color = NodeColor.Red;
                    node = node.Parent;
                }
                else
                {
                    if (sibling.Left.Color == NodeColor.Black)
                    {
                        sibling.Right.Color = NodeColor.Black;
                        sibling.Color = NodeColor.Red;
                        RotateLeft(sibling);
                        sibling = node.Parent.Left;
                    }

                    sibling.Color = node.Parent.Color;
                    node.Parent.Color = NodeColor.Black;
                    sibling.Left.Color = NodeColor.Black;
                    RotateRight(node.Parent);
                    node = Root;
                }
            }
        }

        node.Color = NodeColor.Black;
    }

    private void Transplant(RedBlackNode u, RedBlackNode v)
    {
        if (u.Parent == Nil)
        {
            Root = v;
        }
        else if (u == u.Parent.Left)
        {
            u.Parent.Left = v;
        }
        else
        {
            u.Parent.Right = v;
        }

        v.Parent = u.Parent;
    }

    private RedBlackNode Minimum(RedBlackNode node)
    {
        while (node.Left != Nil)
        {
            node = node.Left;
        }

        return node;
    }

    private void Preorder(RedBlackNode node, List<int> values)
    {
        if (node == Nil)
        {
            return;
        }

        values.Add(node.Value);
        Preorder(node.Left, values);
        Preorder(node.Right, values);
    }

    private void Inorder(RedBlackNode node, List<int> values)
    {
        if (node == Nil)
        {
            return;
        }

        Inorder(node.Left, values);
        values.Add(node.Value);
        Inorder(node.Right, values);
    }

    private void Postorder(RedBlackNode node, List<int> values)
    {
        if (node == Nil)
        {
            return;
        }

        Postorder(node.Left, values);
        Postorder(node.Right, values);
        values.Add(node.Value);
    }
}
