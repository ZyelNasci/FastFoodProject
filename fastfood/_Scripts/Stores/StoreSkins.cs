using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Skins compradas de uma barraca, e qual está em uso
public class StoreSkins
{
    private const string OwnedKey = "owned_skins";
    private const string EquippedKey = "equipped_skin";

    // Avisa que uma skin foi comprada ou trocada
    public event Action Changed;

    // Skin em uso
    public SkinData Equipped { get; private set; }

    private readonly HashSet<SkinData> _owned = new();
    private readonly MoneyManager _money;

    // Guarda de onde sai o dinheiro
    public StoreSkins(MoneyManager money)
    {
        _money = money;
    }

    // Diz se a skin já foi comprada
    public bool IsOwned(SkinData skin)
    {
        return _owned.Contains(skin);
    }

    // Compra a skin e já usa ela. Não faz nada sem dinheiro
    public void TryBuy(SkinData skin)
    {
        if (IsOwned(skin) || !_money.TrySpend(skin.UnlockPrice)) return;

        _owned.Add(skin);
        Equip(skin);
    }

    // Passa a usar uma skin já comprada
    public void Equip(SkinData skin)
    {
        if (!IsOwned(skin) || Equipped == skin) return;

        Equipped = skin;
        Changed?.Invoke();
    }

    // Lê as skins do save. As de preço 0 toda barraca já tem
    public void Load(ConfigFile data, string section, IEnumerable<SkinData> skins)
    {
        string[] owned = data.GetValue(section, OwnedKey, Array.Empty<string>()).AsStringArray();
        string equipped = data.GetValue(section, EquippedKey, "").AsString();

        foreach (SkinData skin in skins.Where(skin => skin.UnlockPrice == 0 || owned.Contains(skin.Id)))
        {
            _owned.Add(skin);
            if (Equipped == null || skin.Id == equipped)
                Equipped = skin;
        }
    }

    // Escreve as skins no save
    public void Save(ConfigFile data, string section)
    {
        data.SetValue(section, OwnedKey, _owned.Select(skin => skin.Id).ToArray());
        data.SetValue(section, EquippedKey, Equipped?.Id ?? "");
    }
}
