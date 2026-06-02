namespace AlgoritmaOdevleriWinForms;

// Red-Black Tree'de her dugum ya kirmizi ya siyah olur.
public enum NodeColor
{
    Red,
    Black
}

// Kirmizi-siyah agactaki dugum yapisi.
public sealed class RedBlackNode
{
    // Dugumun tuttugu sayisal deger.
    public int Value { get; set; }

    // Dengenin korunmasi icin tutulan renk bilgisi.
    public NodeColor Color { get; set; }

    // Sol cocuk referansi.
    public RedBlackNode Left { get; set; } = null!;

    // Sag cocuk referansi.
    public RedBlackNode Right { get; set; } = null!;

    // Ebeveyn referansi.
    public RedBlackNode Parent { get; set; } = null!;

    public RedBlackNode(int value, NodeColor color)
    {
        Value = value;
        Color = color;
    }
}

// Kirmizi-siyah agac:
// BST ozelligini korur ama ek renk kurallari sayesinde dengeli kalir.
public sealed class RedBlackTree
{
    // Gercek null yerine kullanilan ortak sentinel dugum.
    public RedBlackNode Nil { get; }

    // Agacin kok dugumu.
    public RedBlackNode Root { get; private set; }

    public RedBlackTree()
    {
        // Sentinel dugum siyah olmak zorundadir.
        Nil = new RedBlackNode(0, NodeColor.Black);

        // Sentinel kendi kendine baglanir; boylece null kontrolu azalir.
        Nil.Left = Nil;
        Nil.Right = Nil;
        Nil.Parent = Nil;

        // Baslangicta agac bostur; kok sentinel'i gosterir.
        Root = Nil;
    }

    // Agaci bos duruma getirir.
    public void Clear()
    {
        Root = Nil;
    }

    // Aranan deger sentinel degilse bulunmustur.
    public bool Contains(int value)
    {
        return SearchNode(value) != Nil;
    }

    // Yeni dugum ekler ve sonra renk/rotasyon duzeltmelerini yapar.
    public void Insert(int value)
    {
        // Bu uygulamada tekrarli deger eklenmez.
        if (Contains(value))
        {
            return;
        }

        // Yeni dugum RB kurallarina gore once kirmizi eklenir.
        var node = new RedBlackNode(value, NodeColor.Red)
        {
            Left = Nil,
            Right = Nil,
            Parent = Nil
        };

        var parent = Nil;
        var current = Root;

        // Standart BST ekleme yeri bulunur.
        while (current != Nil)
        {
            parent = current;
            current = node.Value < current.Value ? current.Left : current.Right;
        }

        node.Parent = parent;

        // Agac bossa yeni dugum kok olur.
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

        // Renk kurallarini bozan durumlar varsa duzelt.
        FixInsert(node);
    }

    // Dugum siler ve gerekiyorsa siyah-yukseklik dengesini tekrar kurar.
    public void Delete(int value)
    {
        var node = SearchNode(value);
        if (node == Nil)
        {
            return;
        }

        // y silinecek veya yeri degisecek gercek dugumu temsil eder.
        var y = node;
        var yOriginalColor = y.Color;
        RedBlackNode x;

        // Sol cocuk yoksa sag cocuk yukari tasinir.
        if (node.Left == Nil)
        {
            x = node.Right;
            Transplant(node, node.Right);
        }
        // Sag cocuk yoksa sol cocuk yukari tasinir.
        else if (node.Right == Nil)
        {
            x = node.Left;
            Transplant(node, node.Left);
        }
        else
        {
            // Iki cocuk varsa sag alt agactaki en kucuk dugum secilir.
            y = Minimum(node.Right);
            yOriginalColor = y.Color;
            x = y.Right;

            // Successor dogrudan silinen dugumun cocuguysa bag farkli kurulur.
            if (y.Parent == node)
            {
                x.Parent = y;
            }
            else
            {
                // Successor kendi yerinden cikarilip sag alt agac baglanir.
                Transplant(y, y.Right);
                y.Right = node.Right;
                y.Right.Parent = y;
            }

            // Successor silinen dugumun yerine yerlestirilir.
            Transplant(node, y);
            y.Left = node.Left;
            y.Left.Parent = y;
            y.Color = node.Color;
        }

        // Siyah bir dugum kaybolduysa RB kurallari bozulabilir.
        if (yOriginalColor == NodeColor.Black)
        {
            FixDelete(x);
        }
    }

    // KLR dolasim sonucu liste doner.
    public List<int> Preorder()
    {
        var values = new List<int>();
        Preorder(Root, values);
        return values;
    }

    // LKR dolasim sonucu liste doner.
    public List<int> Inorder()
    {
        var values = new List<int>();
        Inorder(Root, values);
        return values;
    }

    // LRK dolasim sonucu liste doner.
    public List<int> Postorder()
    {
        var values = new List<int>();
        Postorder(Root, values);
        return values;
    }

    // Standart BST aramasi sentinel mantigiyla yapilir.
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

    // Sola rotasyon:
    // x asagi iner, sag cocugu y yukari cikar.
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

    // Saga rotasyon:
    // y asagi iner, sol cocugu x yukari cikar.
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

    // Eklemeden sonra arka arkaya iki kirmizi dugum gibi ihlalleri giderir.
    private void FixInsert(RedBlackNode node)
    {
        while (node.Parent.Color == NodeColor.Red)
        {
            // Ebeveyn buyuk ebeveynin sol cocuguysa simetrik olmayan ilk yari.
            if (node.Parent == node.Parent.Parent.Left)
            {
                var uncle = node.Parent.Parent.Right;

                // Amca kirmiziysa sadece yeniden renklendirme yeter.
                if (uncle.Color == NodeColor.Red)
                {
                    node.Parent.Color = NodeColor.Black;
                    uncle.Color = NodeColor.Black;
                    node.Parent.Parent.Color = NodeColor.Red;
                    node = node.Parent.Parent;
                }
                else
                {
                    // Ic bukum varsa once sola donup duz cizgiye cevir.
                    if (node == node.Parent.Right)
                    {
                        node = node.Parent;
                        RotateLeft(node);
                    }

                    // Sonra renkleri degistirip saga rotasyon uygula.
                    node.Parent.Color = NodeColor.Black;
                    node.Parent.Parent.Color = NodeColor.Red;
                    RotateRight(node.Parent.Parent);
                }
            }
            else
            {
                // Burasi yukaridaki mantigin sag-sol ayna goruntusudur.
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

        // RB Tree kuralina gore kok her zaman siyahtir.
        Root.Color = NodeColor.Black;
    }

    // Silmeden sonra eksilen siyah yuksekligi duzeltir.
    private void FixDelete(RedBlackNode node)
    {
        while (node != Root && node.Color == NodeColor.Black)
        {
            if (node == node.Parent.Left)
            {
                var sibling = node.Parent.Right;

                // Kardes kirmiziysa once rotasyonla siyah kardes durumuna gec.
                if (sibling.Color == NodeColor.Red)
                {
                    sibling.Color = NodeColor.Black;
                    node.Parent.Color = NodeColor.Red;
                    RotateLeft(node.Parent);
                    sibling = node.Parent.Right;
                }

                // Kardesin iki cocugu da siyahsa siyah eksikligi yukari tasinir.
                if (sibling.Left.Color == NodeColor.Black && sibling.Right.Color == NodeColor.Black)
                {
                    sibling.Color = NodeColor.Red;
                    node = node.Parent;
                }
                else
                {
                    // Dis taraf siyahsa once ic tarafi disa cevir.
                    if (sibling.Right.Color == NodeColor.Black)
                    {
                        sibling.Left.Color = NodeColor.Black;
                        sibling.Color = NodeColor.Red;
                        RotateRight(sibling);
                        sibling = node.Parent.Right;
                    }

                    // Son duzeltme: ebeveyn rengi kardese verilir ve rotasyon yapilir.
                    sibling.Color = node.Parent.Color;
                    node.Parent.Color = NodeColor.Black;
                    sibling.Right.Color = NodeColor.Black;
                    RotateLeft(node.Parent);
                    node = Root;
                }
            }
            else
            {
                // Burasi ustteki durumlarin tam ayna goruntusudur.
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

        // Duzenleme sonunda dugum siyaha cekilir.
        node.Color = NodeColor.Black;
    }

    // Bir alt agaci baska bir alt agacin yerine takar.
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

    // Verilen alt agactaki en soldaki dugum minimumdur.
    private RedBlackNode Minimum(RedBlackNode node)
    {
        while (node.Left != Nil)
        {
            node = node.Left;
        }

        return node;
    }

    // Preorder dolasim.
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

    // Inorder dolasim.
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

    // Postorder dolasim.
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
