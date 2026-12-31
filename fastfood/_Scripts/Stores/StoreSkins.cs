using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Skins de uma barraca: as compradas, que só ela usa, e as que estão em uso, uma de cada categoria
public class StoreSkins
{
    private const string OwnedKey = "owned_skins";
    private const string EquippedKey = "equipped_skins";

    // Avisa que uma skin foi comprada ou trocada
    public event Action Changed;

    // Skins compradas por esta barraca. Num save antigo, as grátis também podem estar aqui
    public IReadOnlyCollection<SkinData> Bought => _owned;

    // Skins em uso
    public IEnumerable<SkinData> Equipped => _equipped.Values;

    private readonly HashSet<SkinData> _owned = new();
    private readonly Dictionary<SkinCategory, SkinData> _equipped = new();
    private readonly Wallet _money;

    // Guarda de onde sai o dinheiro
    public StoreSkins(Wallet money)
    {
        _money = money;
    }

    // Devolve a skin em uso de uma categoria, ou nulo
    public SkinData GetEquipped(SkinCategory category)
    {
        return _equipped.GetValueOrDefault(category);
    }

    // Conta quantas skins em uso são iguais às de outra barraca. As grátis não contam
    public int CountMatches(StoreSkins other)
    {
        return Equipped.Count(skin => skin.UnlockPrice > 0 && other.IsEquipped(skin));
    }

    // Diz se esta barraca tem a skin. As de preço 0 já vêm com ela
    public bool IsOwned(SkinData skin)
    {
        return skin.UnlockPrice == 0 || _owned.Contains(skin);
    }

    // Diz se a skin está em uso nesta barraca
    public bool IsEquipped(SkinData skin)
    {
        return GetEquipped(skin.Category) == skin;
    }

    // Compra a skin e já começa a usar. Não faz nada sem dinheiro
    public void TryBuy(SkinData skin)
    {
        if (IsOwned(skin) || !_money.TrySpend(skin.UnlockPrice)) return;

        _owned.Add(skin);
        Equip(skin);
    }

    // Passa a usar uma skin já comprada, no lugar da outra da mesma categoria
    public void Equip(SkinData skin)
    {
        if (!IsOwned(skin) || IsEquipped(skin)) return;

        _equipped[skin.Category] = skin;
        Changed?.Invoke();
    }

    // Lê do save as skins compradas e as em uso. Sem nada salvo, usa a mais barata de cada categoria.
    // Num save de quando as skins valiam para todas, a barraca fica com as que já estava usando
    public void Load(ConfigFile data, string section, IEnumerable<SkinData> skins)
    {
        string[] equipped = data.GetValue(section, EquippedKey, Array.Empty<string>()).AsStringArray();
        string[] owned = data.GetValue(section, OwnedKey, equipped).AsStringArray();

        foreach (SkinData skin in skins)
        {
            if (owned.Contains(skin.Id))
                _owned.Add(skin);

            if (IsOwned(skin) && (equipped.Contains(skin.Id) || !_equipped.ContainsKey(skin.Category)))
                _equipped[skin.Category] = skin;
        }
    }

    // Escreve no save as skins compradas e as em uso
    public void Save(ConfigFile data, string section)
    {
        data.SetValue(section, OwnedKey, _owned.Select(skin => skin.Id).ToArray());
        data.SetValue(section, EquippedKey, _equipped.Values.Select(skin => skin.Id).ToArray());
    }
}
