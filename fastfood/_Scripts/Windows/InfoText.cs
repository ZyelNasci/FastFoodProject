using System;

// Textos de um balão de informação, já traduzidos: o nome, a explicação e os valores, que ficam em destaque.
// Com GetStoreNote, cada loja também mostra uma etiqueta com algo sobre ela, enquanto o mouse está no item.
// Com GetBuyNote, a etiqueta muda enquanto o mouse está no botão de compra, para mostrar quem recebe
public record InfoText(string Title, string Body, string Values = "", Func<FoodStore, StoreNote> GetStoreNote = null, Func<FoodStore, StoreNote> GetBuyNote = null);
