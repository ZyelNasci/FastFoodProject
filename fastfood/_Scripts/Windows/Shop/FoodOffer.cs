using Godot;
using System.Linq;

// Oferta de uma comida: compra e, depois, sobe de nível. O segundo botão troca pela que está à venda
public class FoodOffer : ShopOffer
{
    private readonly FoodStore _store;
    private readonly FoodData _food;

    public override string Title => _food.DisplayName;
    public override Texture2D Icon => _food.Texture;
    public override string Info => IsOwned ? $"{Level}/{_store.Settings.MaxFoodLevel}" : SalePrice;
    public override string StatusText => IsOwned && _store.FoodLevels.IsMaxed(_food) ? "Max" : null;
    public override double Price => IsOwned ? _store.FoodLevels.GetNextPrice(_food) : _food.UnlockPrice;
    public override string Gain => IsOwned ? $"+{GetLevelPercent(_store.Settings)}%" : "";
    public override string PurchaseId => IsOwned ? $"{_food.Id} {Level}" : _food.Id;

    // Os níveis de uma comida guardada não chamam a atenção, senão a bolinha ficaria quase sempre acesa
    public override bool IsNews => !IsOwned || _store.IsEquipped(_food);

    public override string SelectText => !IsOwned ? null : _store.IsEquipped(_food) ? "In use" : "Use";
    public override string SelectInfo => SalePrice;
    public override bool CanSelect => IsOwned && !_store.IsEquipped(_food);

    private bool IsOwned => _store.IsOwned(_food);
    private int Level => _store.FoodLevels.GetLevel(_food);
    private string SalePrice => MoneyManager.Format(_store.GetSalePrice(_food));

    // Explica a troca e os níveis, e mostra quanto ela rende agora e no próximo nível, com os centavos
    public override InfoText Details
    {
        get
        {
            string values = LanguageManager.Translate("Earns {0} per sale", MoneyManager.FormatExact(_store.GetSalePrice(_food)));
            if (IsOwned && !_store.FoodLevels.IsMaxed(_food))
                values += "\n" + LanguageManager.Translate("Next level: {0}", MoneyManager.FormatExact(_store.GetSalePrice(_food, extraLevels: 1)));

            string levels = LanguageManager.Translate("Each level adds {0}% to its value.", GetLevelPercent(_store.Settings));
            return new InfoText(LanguageManager.Translate(Title), $"{GetCategoryRule(_food.Category)}\n{levels}{GetComboLines(_store, _food)}", values);
        }
    }

    // Uma linha para cada combo de que a comida faz parte, ou nada
    public static string GetComboLines(FoodStore store, FoodData food)
    {
        return string.Concat(store.GetCombosWith(food).Select(combo => "\n" + combo.Describe()));
    }

    // Guarda a barraca e a comida
    public FoodOffer(FoodStore store, FoodData food)
    {
        _store = store;
        _food = food;
    }

    // Explica que só uma comida de cada categoria fica à venda
    public static string GetCategoryRule(FoodCategory category)
    {
        return LanguageManager.Translate(category switch
        {
            FoodCategory.MainDish => "Each store sells one main dish at a time.",
            FoodCategory.Side => "Each store sells one side at a time.",
            _ => "Each store sells one drink at a time."
        });
    }

    // Quanto cada nível aumenta o valor de uma comida, em porcentagem
    public static string GetLevelPercent(StoreSettings settings)
    {
        double percent = System.Math.Round(settings.FoodLevelBonus * 100.0, 1);
        return LanguageManager.FormatNumber(percent, percent % 1.0 == 0.0 ? 0 : 1);
    }

    // Só não pode no nível máximo ou sem dinheiro
    public override bool CanPress()
    {
        return StatusText == null && _store.Money.Total >= Price;
    }

    // Compra a comida, ou o próximo nível se ela já foi comprada
    public override void Press()
    {
        if (IsOwned)
            _store.TryLevelUp(_food);
        else
            _store.TryBuy(_food);
    }

    // Passa a vender
    public override void Select()
    {
        _store.Equip(_food);
    }
}
