using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// Autoload. Guarda as skins que o jogador comprou. Elas valem para todas as barracas
public partial class SkinManager : Node
{
    private const string Section = "player";
    private const string OwnedKey = "owned_skins";

    // Avisa que uma skin foi comprada
    [Signal] public delegate void OwnedChangedEventHandler();

    private readonly HashSet<string> _owned = new();
    private SaveManager _save;
    private MoneyManager _money;

    // Lê as skins compradas e passa a participar do save
    public override void _Ready()
    {
        _save = GetNode<SaveManager>("/root/SaveManager");
        _money = GetNode<MoneyManager>("/root/MoneyManager");
        _owned.UnionWith(_save.Data.GetValue(Section, OwnedKey, Array.Empty<string>()).AsStringArray());
        _save.Saving += data => data.SetValue(Section, OwnedKey, _owned.ToArray());
        _save.ProgressReset += _owned.Clear;
    }

    // Diz se o jogador tem a skin. As de preço 0 já vêm com o jogo
    public bool IsOwned(SkinData skin)
    {
        return skin.UnlockPrice == 0 || _owned.Contains(skin.Id);
    }

    // Compra a skin. Não faz nada sem dinheiro
    public void TryBuy(SkinData skin)
    {
        if (IsOwned(skin) || !_money.TrySpend(skin.UnlockPrice)) return;

        _owned.Add(skin.Id);
        _save.RequestSave();
        EmitSignal(SignalName.OwnedChanged);
    }
}
