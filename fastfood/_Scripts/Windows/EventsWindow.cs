using Godot;
using System.Collections.Generic;
using System.Linq;

// Loja de eventos, no lugar do menu principal. Mostra também quanto falta para o próximo evento sorteado
public partial class EventsWindow : OfferWindow
{
    private const string GroupName = "EventsWindow";

    private GameEventManager _events;
    private Label _timer;

    // Procura a loja de eventos na cena
    public static EventsWindow Find(SceneTree tree)
    {
        return tree.GetFirstNodeInGroup(GroupName) as EventsWindow;
    }

    // Guarda quem controla os eventos
    public override void _Ready()
    {
        base._Ready();
        AddToGroup(GroupName);
        _events = GameEventManager.Find(GetTree());
        _timer = GetNode<Label>("Timer");
    }

    // Abre no lugar do menu principal
    public void OpenFor(MainMenuWindow menu)
    {
        ShowTabs(Tabs);
        AttachTo(menu);
    }

    // Mantém os tempos e os botões em dia. Fechada, a janela não processa
    public override void _Process(double delta)
    {
        base._Process(delta);
        _timer.Text = LanguageManager.Translate("Next event {0}", EventOffer.FormatTime(_events.NextDelay));
        RefreshItems();
    }

    // Uma oferta por evento
    protected override IEnumerable<ShopOffer> GetOffers(ShopTab tab)
    {
        return Catalog.Events.Select(gameEvent => new EventOffer(_events, gameEvent));
    }
}
