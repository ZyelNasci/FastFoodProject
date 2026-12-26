using Godot;

// O que a etiqueta de uma barraca mostra: uma imagem e um texto, ou a marca de que ela tem ou não o item.
// O IconScale é o tamanho da imagem dentro da etiqueta, que já é desenhada em dobro.
// O WillBuy diz se a barraca entra na compra do botão embaixo do mouse. Nulo é quando o mouse não está no botão
public record StoreNote(Texture2D Icon, string Text = "", bool? HasItem = null, float IconScale = 1f, bool? WillBuy = null);
