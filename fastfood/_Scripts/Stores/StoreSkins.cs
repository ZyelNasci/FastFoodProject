using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Skins em uso numa barraca, uma de cada categoria
public class StoreSkins
{
    private const string EquippedKey = "equipped_skins";

    // Avisa que uma skin foi trocada
    public event Action Changed;

    // Skins em uso
    public IEnumerable<SkinData> Equipped => _equipped.Values;

    private readonly Dictionary<SkinCategory, SkinData> _equipped = new();
    private readonly SkinManager _manager;

    // Guarda quem sabe quais skins foram compradas
    public StoreSkins(SkinManager manager)
    {
        _manager = manager;
    }

    // Devolve a skin em uso de uma categoria, ou nulo
    public SkinData GetEquipped(SkinCategory category)
    {
        return _equipped.GetValueOrDefault(category);
    }

    // Diz se a skin está em uso nesta barraca
    public bool IsEquipped(SkinData skin)
    {
        return GetEquipped(skin.Category) == skin;
    }

    // Passa a usar uma skin já comprada, no lugar da outra da mesma categoria
    public void Equip(SkinData skin)
    {
        if (!_manager.IsOwned(skin) || IsEquipped(skin)) return;

        _equipped[skin.Category] = skin;
        Changed?.Invoke();
    }

    // Lê do save as skins em uso. Sem nada salvo, usa a mais barata de cada categoria
    public void Load(ConfigFile data, string section, IEnumerable<SkinData> skins)
    {
        string[] equipped = data.GetValue(section, EquippedKey, Array.Empty<string>()).AsStringArray();

        foreach (SkinData skin in skins.Where(_manager.IsOwned))
        {
            if (equipped.Contains(skin.Id) || !_equipped.ContainsKey(skin.Category))
                _equipped[skin.Category] = skin;
        }
    }

    // Escreve no save as skins em uso
    public void Save(ConfigFile data, string section)
    {
        data.SetValue(section, EquippedKey, _equipped.Values.Select(skin => skin.Id).ToArray());
    }
}
