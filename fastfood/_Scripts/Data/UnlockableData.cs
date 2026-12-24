using Godot;

// Base do que se compra uma vez no Shop
[GlobalClass]
public abstract partial class UnlockableData : Resource
{
    /// <summary>Nome que aparece no Shop.</summary>
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Quanto custa no Shop. Com 0, toda barraca já começa com ele.</summary>
    [Export(PropertyHint.Range, "0,100000,1,or_greater")] public int UnlockPrice { get; private set; }

    // Nome usado no save, que é o nome do arquivo
    public string Id => ResourcePath.GetFile().GetBaseName();
}
