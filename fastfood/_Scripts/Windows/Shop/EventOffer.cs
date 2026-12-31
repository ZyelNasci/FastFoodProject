using Godot;

// Oferta de um evento, paga com Royalties. Depois da compra, o botão mostra quanto falta para comprar de novo
public class EventOffer : ShopOffer
{
    private readonly GameEventManager _events;
    private readonly GameEventData _event;

    private double Cooldown => _events.Shop.GetCooldown(_event);

    public override string Title => _event.DisplayName;
    public override Texture2D Icon => _event.Icon;

    // Quanto ele dura ou, se está acontecendo, quanto falta para acabar
    public override string Info => FormatTime(_events.IsActive(_event.Type) ? _events.GetRemaining(_event.Type) : _event.Duration);
    public override string StatusText => Cooldown > 0.0 ? FormatTime(Cooldown) : null;
    public override double Price => _events.Shop.GetPrice(_event);
    public override string PriceText => MoneyManager.FormatRoyaltyPrice(Price);

    // Só para testes: começa o evento de graça, sem espera. Tirar antes de lançar o jogo
    public override string SelectText => "Test";
    public override bool CanSelect => true;

    // Explica o evento e diz a espera entre as compras
    public override InfoText Details => new(LanguageManager.TranslateInline(Title), LanguageManager.Translate(_event.Details),
        LanguageManager.Translate("Lasts {0}", FormatTime(_event.Duration)) + "\n" + LanguageManager.Translate("Buy again after {0}", FormatTime(_events.Shop.GetFullCooldown(_event))));

    // Guarda o evento
    public EventOffer(GameEventManager events, GameEventData gameEvent)
    {
        _events = events;
        _event = gameEvent;
    }

    // Escreve um tempo em minutos e segundos
    public static string FormatTime(double time)
    {
        int seconds = Mathf.CeilToInt(time);
        return $"{seconds / 60}:{seconds % 60:00}";
    }

    // Só não pode durante a espera ou sem dinheiro
    public override bool CanPress()
    {
        return _events.Shop.CanBuy(_event);
    }

    // Compra, e o evento começa na hora
    public override void Press()
    {
        _events.TryBuy(_event);
    }

    // Começa de graça, para testar
    public override void Select()
    {
        _events.Start(_event);
    }
}
