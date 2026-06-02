namespace AlgoritmaOdevleriWinForms;

// Ikili arama agacindaki her dugum tek bir tam sayi degeri tutar.
public sealed class BstNode
{
    // Dugumun sakladigi sayi.
    public int Value { get; set; }

    // Mevcut degerden kucuk olanlar sol alt agaca gider.
    public BstNode? Left { get; set; }

    // Mevcut degerden buyuk olanlar sag alt agaca gider.
    public BstNode? Right { get; set; }

    public BstNode(int value)
    {
        // Ilk olusturulurken dugumun degeri atanir.
        Value = value;
    }
}

// Klasik Binary Search Tree islemlerini yurutur.
public sealed class BinarySearchTree
{
    // Agacin baslangic noktasi kok" dugumdur.
    public BstNode? Root { get; private set; }

    // Tum agaci sifirlamak icin koku bos yapar.
    public void Clear()
    {
        Root = null;
    }

    // Disaridan ekleme istegi geldiginde recursive yardimci metodu kullanir.
    public void Insert(int value)
    {
        Root = Insert(Root, value);
    }

    // Belirli bir degerin agacta olup olmadigini iteratif olarak arar.
    public bool Contains(int value)
    {
        // Arama kokten baslar.
        var current = Root;

        while (current is not null)
        {
            // Aranan deger bulunduysa hemen true donulur.
            if (value == current.Value)
            {
                return true;
            }

            // Kucukse sola, buyukse saga gidilir.
            current = value < current.Value ? current.Left : current.Right;
        }

        // Bos dala dusulduyse deger yoktur.
        return false;
    }

    // Silme istegi de recursive yardimciya devredilir.
    public void Delete(int value)
    {
        Root = Delete(Root, value);
    }

    // KLR sirasinda dolasim sonucu elde edilen listeyi doner.
    public List<int> Preorder()
    {
        var values = new List<int>();
        Preorder(Root, values);
        return values;
    }

    // LKR sirasinda dolasim sonucu elde edilen listeyi doner.
    public List<int> Inorder()
    {
        var values = new List<int>();
        Inorder(Root, values);
        return values;
    }

    // LRK sirasinda dolasim sonucu elde edilen listeyi doner.
    public List<int> Postorder()
    {
        var values = new List<int>();
        Postorder(Root, values);
        return values;
    }

    // Recursive ekleme mantigi:
    // 1. Bos yere geldiysek yeni dugum olustur.
    // 2. Kucukse sola, buyukse saga in.
    // 3. Ayni deger varsa hicbir sey yapmadan mevcut dugumu don.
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

    // Recursive silme mantigi:
    // 1. Dugumu bulana kadar sola veya saga in.
    // 2. Tek cocuk veya hic cocuk yoksa uygun alt agaci yukari tasir.
    // 3. Iki cocuk varsa sag alt agactaki en kucuk dugumle degistirir.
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

        // Sol cocuk yoksa yerini sag cocuk alir.
        if (node.Left is null)
        {
            return node.Right;
        }

        // Sag cocuk yoksa yerini sol cocuk alir.
        if (node.Right is null)
        {
            return node.Left;
        }

        // Iki cocuk varsa inorder successor kullanilir.
        var successor = FindMin(node.Right);

        // Silinen dugumun degeri successor ile degistirilir.
        node.Value = successor.Value;

        // Successor sag alt agactan tekrar silinir.
        node.Right = Delete(node.Right, successor.Value);
        return node;
    }

    // Verilen alt agactaki en soldaki dugum minimum degerdir.
    private static BstNode FindMin(BstNode node)
    {
        while (node.Left is not null)
        {
            node = node.Left;
        }

        return node;
    }

    // Preorder: once kok, sonra sol, sonra sag.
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

    // Inorder: once sol, sonra kok, sonra sag.
    // BST icin bu siralama sonucunda liste kucukten buyuge gelir.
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

    // Postorder: once sol, sonra sag, sonra kok.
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
